using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Programator.Engine;

public record DrawTextCommand(string Text, double X, double Y, double Size, string Color);

public class SpriteState
{
    public string Name { get; set; } = "";
    public Dictionary<string, object> Props { get; } = new(StringComparer.OrdinalIgnoreCase);

    public double X { get => GetDouble("x", 100); set => Props["x"] = value; }
    public double Y { get => GetDouble("y", 100); set => Props["y"] = value; }
    public double Size { get => GetDouble("rozmiar", GetDouble("size", 48)); set => Props["rozmiar"] = value; }
    public double Width => GetDouble("szerokość", GetDouble("szerokosc", GetDouble("width", Size)));
    public double Height => GetDouble("wysokość", GetDouble("wysokosc", GetDouble("height", Size)));
    public string Image => GetString("obraz", GetString("image", "gracz"));
    public string Color => GetString("kolor", GetString("color", "#38BDF8"));

    public double GetDouble(string key, double fallback = 0)
    {
        if (Props.TryGetValue(key, out var val))
        {
            if (val is double d) return d;
            if (val is int i) return i;
            if (double.TryParse(val?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)) return parsed;
        }
        return fallback;
    }

    public string GetString(string key, string fallback = "")
    {
        return Props.TryGetValue(key, out var val) && val != null ? val.ToString() ?? fallback : fallback;
    }
}

public class CodeLine
{
    public int Number { get; set; }
    public int Indent { get; set; }
    public string Text { get; set; } = "";
}

public class CollisionHandler
{
    public string SpriteA { get; set; } = "";
    public string SpriteB { get; set; } = "";
    public List<CodeLine> Body { get; set; } = new();
}

public class ClickHandler
{
    public string SpriteName { get; set; } = "";
    public List<CodeLine> Body { get; set; } = new();
}

public class ProgramatorEngine
{
    public string SceneName { get; private set; } = "Gra";
    public double SceneWidth { get; private set; } = 800;
    public double SceneHeight { get; private set; } = 560;
    public string Background { get; private set; } = "niebo";

    public Dictionary<string, object> SceneVars { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> StrictTypes { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, SpriteState> Sprites { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<CodeLine>> Functions { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<CodeLine> StartBlock { get; } = new();
    public List<CodeLine> FrameBlock { get; } = new();
    public List<CollisionHandler> Collisions { get; } = new();
    public List<ClickHandler> ClickHandlers { get; } = new();

    public List<DrawTextCommand> DrawCommands { get; } = new();
    public List<string> Logs { get; } = new();
    public List<string> Errors { get; } = new();
    public bool StrictMode { get; set; }

    // Ścieżki bazowe i fiszki (v1.5)
    public string? ActiveProjectDir { get; set; }
    public string? CustomFlashcardsPath { get; set; }
    private readonly List<object> _flashQuestions = new();
    private readonly List<object> _flashAnswers = new();

    // Stan wejścia (klawiatura + mysz v1.5)
    private readonly HashSet<string> _pressedKeys = new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<(double x, double y)> _pendingClicks = new();
    private double _mouseX;
    private double _mouseY;

    private readonly Random _rng = new();
    private readonly HashSet<string> _activeCollisions = new();
    private int _stepBudget;

    public void SetKey(string key, bool down)
    {
        if (down) _pressedKeys.Add(key);
        else _pressedKeys.Remove(key);
    }

    public void ClearKeys()
    {
        _pressedKeys.Clear();
        _pendingClicks.Clear();
    }

    public void SetMousePos(double x, double y)
    {
        _mouseX = x;
        _mouseY = y;
    }

    public void RegisterClick(double x, double y)
    {
        _mouseX = x;
        _mouseY = y;
        _pendingClicks.Enqueue((x, y));
    }

    public bool Compile(string source, bool strictMode)
    {
        StrictMode = strictMode;
        SceneName = "Gra";
        SceneWidth = 800;
        SceneHeight = 560;
        Background = "niebo";
        SceneVars.Clear();
        StrictTypes.Clear();
        Sprites.Clear();
        Functions.Clear();
        StartBlock.Clear();
        FrameBlock.Clear();
        Collisions.Clear();
        ClickHandlers.Clear();
        DrawCommands.Clear();
        Logs.Clear();
        Errors.Clear();
        _activeCollisions.Clear();
        _pendingClicks.Clear();
        _flashQuestions.Clear();
        _flashAnswers.Clear();

        var rawLines = source.Replace("\r\n", "\n").Split('\n');
        var lines = new List<CodeLine>();

        for (int i = 0; i < rawLines.Length; i++)
        {
            string clean = StripComment(rawLines[i]);
            if (string.IsNullOrWhiteSpace(clean)) continue;
            int indent = CountIndent(clean);
            lines.Add(new CodeLine { Number = i + 1, Indent = indent, Text = clean.Trim() });
        }

        int idx = 0;
        while (idx < lines.Count)
        {
            var line = lines[idx];
            string t = line.Text;

            if (Regex.IsMatch(t, @"^(scena|scene)\s+", RegexOptions.IgnoreCase))
            {
                if (!t.EndsWith(":"))
                {
                    Errors.Add($"Linia {line.Number}: Po definicji sceny zabrakło dwukropka ':'.");
                    return false;
                }
                var m = Regex.Match(t, @"^(?:scena|scene)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)(?:\s*\(\s*(\d+)\s*,\s*(\d+)\s*\))?\s*:$", RegexOptions.IgnoreCase);
                if (!m.Success)
                {
                    Errors.Add($"Linia {line.Number}: Niepoprawna deklaracja sceny. Przykład: scena Gra (800, 560):");
                    return false;
                }
                SceneName = m.Groups[1].Value;
                if (m.Groups[2].Success) SceneWidth = double.Parse(m.Groups[2].Value);
                if (m.Groups[3].Success) SceneHeight = double.Parse(m.Groups[3].Value);

                var body = CollectBlock(lines, ref idx, line.Indent);
                foreach (var b in body)
                {
                    ParseDeclaration(b, SceneVars, $"{SceneName}.");
                }
                if (SceneVars.TryGetValue("tło", out var bg1)) Background = bg1?.ToString() ?? "niebo";
                if (SceneVars.TryGetValue("background", out var bg2)) Background = bg2?.ToString() ?? "niebo";
                continue;
            }

            if (Regex.IsMatch(t, @"^(duszek|sprite)\s+", RegexOptions.IgnoreCase))
            {
                if (!t.EndsWith(":"))
                {
                    Errors.Add($"Linia {line.Number}: Po nazwie duszka zabrakło dwukropka ':'.");
                    return false;
                }
                var m = Regex.Match(t, @"^(?:duszek|sprite)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s*:$", RegexOptions.IgnoreCase);
                if (!m.Success)
                {
                    Errors.Add($"Linia {line.Number}: Niepoprawna nazwa duszka.");
                    return false;
                }
                var sp = new SpriteState { Name = m.Groups[1].Value };
                Sprites[sp.Name] = sp;
                var body = CollectBlock(lines, ref idx, line.Indent);
                foreach (var b in body)
                {
                    ParseDeclaration(b, sp.Props, $"{sp.Name}.");
                }
                continue;
            }

            if (Regex.IsMatch(t, @"^(funkcja|func)\s+", RegexOptions.IgnoreCase))
            {
                if (!t.EndsWith(":"))
                {
                    Errors.Add($"Linia {line.Number}: Po definicji funkcji zabrakło dwukropka ':'.");
                    return false;
                }
                var m = Regex.Match(t, @"^(?:funkcja|func)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s*\(\s*\)\s*:$", RegexOptions.IgnoreCase);
                if (!m.Success)
                {
                    Errors.Add($"Linia {line.Number}: Niepoprawna definicja funkcji. Przykład: funkcja nowe_zadanie():");
                    return false;
                }
                string fname = m.Groups[1].Value;
                Functions[fname] = CollectBlock(lines, ref idx, line.Indent);
                continue;
            }

            if (Regex.IsMatch(t, @"^start\s*:$", RegexOptions.IgnoreCase))
            {
                StartBlock.AddRange(CollectBlock(lines, ref idx, line.Indent));
                continue;
            }

            if (Regex.IsMatch(t, @"^(klatka|frame)\s*:$", RegexOptions.IgnoreCase))
            {
                FrameBlock.AddRange(CollectBlock(lines, ref idx, line.Indent));
                continue;
            }

            if (Regex.IsMatch(t, @"^(gdy|when)\s+", RegexOptions.IgnoreCase))
            {
                if (!t.EndsWith(":"))
                {
                    Errors.Add($"Linia {line.Number}: Po zdarzeniu 'gdy ...' zabrakło dwukropka ':'.");
                    return false;
                }

                // Zdarzenie kliknięcia myszą w duszka: gdy kliknięto KartaA: / when clicked CardA:
                var clickMatch = Regex.Match(t, @"^(?:gdy|when)\s+(?:kliknięto|kliknieto|clicked)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s*:$", RegexOptions.IgnoreCase);
                if (clickMatch.Success)
                {
                    var body = CollectBlock(lines, ref idx, line.Indent);
                    ClickHandlers.Add(new ClickHandler
                    {
                        SpriteName = clickMatch.Groups[1].Value,
                        Body = body
                    });
                    continue;
                }

                // Zdarzenie kolizji: gdy A dotknie B:
                var colMatch = Regex.Match(t, @"^(?:gdy|when)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s+(?:dotknie|touches)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s*:$", RegexOptions.IgnoreCase);
                if (colMatch.Success)
                {
                    var body = CollectBlock(lines, ref idx, line.Indent);
                    Collisions.Add(new CollisionHandler
                    {
                        SpriteA = colMatch.Groups[1].Value,
                        SpriteB = colMatch.Groups[2].Value,
                        Body = body
                    });
                    continue;
                }

                Errors.Add($"Linia {line.Number}: Niepoprawne zdarzenie. Użyj 'gdy A dotknie B:' lub 'gdy kliknięto Duszek:'.");
                return false;
            }

            Errors.Add($"Linia {line.Number}: Nieznana instrukcja na poziomie głównym: '{t}'.");
            return false;
        }

        if (Errors.Count > 0) return false;

        try
        {
            _stepBudget = 8000;
            ExecuteBlock(StartBlock, new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            Errors.Add(ex.Message);
            return false;
        }

        return Errors.Count == 0;
    }

    public bool StepFrame()
    {
        if (Errors.Count > 0) return false;
        DrawCommands.Clear();
        _stepBudget = 8000;

        try
        {
            // 1. Obsłuż kliknięcia myszą w duszki (v1.5)
            while (_pendingClicks.Count > 0)
            {
                var (cx, cy) = _pendingClicks.Dequeue();
                foreach (var handler in ClickHandlers)
                {
                    if (Sprites.TryGetValue(handler.SpriteName, out var sp) && IsPointInSprite(cx, cy, sp))
                    {
                        ExecuteBlock(handler.Body, new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase));
                    }
                }
            }

            // 2. Główna pętla klatki
            ExecuteBlock(FrameBlock, new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase));

            // 3. Kolizje między duszkami
            foreach (var col in Collisions)
            {
                if (!Sprites.TryGetValue(col.SpriteA, out var a) || !Sprites.TryGetValue(col.SpriteB, out var b))
                    continue;

                string pairKey = $"{col.SpriteA}|{col.SpriteB}";
                bool touching = AreTouching(a, b);
                if (touching && !_activeCollisions.Contains(pairKey))
                {
                    _activeCollisions.Add(pairKey);
                    ExecuteBlock(col.Body, new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase));
                }
                else if (!touching)
                {
                    _activeCollisions.Remove(pairKey);
                }
            }
        }
        catch (Exception ex)
        {
            Errors.Add(ex.Message);
            return false;
        }

        return Errors.Count == 0;
    }

    public Dictionary<string, string> GetMemorySnapshot()
    {
        var snap = new Dictionary<string, string>();
        foreach (var kv in SceneVars)
        {
            string typeTag = StrictTypes.TryGetValue($"{SceneName}.{kv.Key}", out var t) ? $" [{t}]" : "";
            snap[$"{SceneName}.{kv.Key}{typeTag}"] = FormatVal(kv.Value);
        }
        if (_flashQuestions.Count > 0)
            snap["Fiszki (wczytane)"] = $"{_flashQuestions.Count} par";
        snap["Mysz (x, y)"] = $"({Math.Round(_mouseX)}, {Math.Round(_mouseY)})";

        foreach (var sp in Sprites.Values)
        {
            snap[$"{sp.Name} (x, y)"] = $"({Math.Round(sp.X, 1)}, {Math.Round(sp.Y, 1)})";
            foreach (var kv in sp.Props)
            {
                if (kv.Key.Equals("x", StringComparison.OrdinalIgnoreCase) ||
                    kv.Key.Equals("y", StringComparison.OrdinalIgnoreCase) ||
                    kv.Key.Equals("obraz", StringComparison.OrdinalIgnoreCase) ||
                    kv.Key.Equals("image", StringComparison.OrdinalIgnoreCase) ||
                    kv.Key.Equals("kolor", StringComparison.OrdinalIgnoreCase) ||
                    kv.Key.Equals("color", StringComparison.OrdinalIgnoreCase)) continue;
                snap[$"{sp.Name}.{kv.Key}"] = FormatVal(kv.Value);
            }
        }
        return snap;
    }

    private static bool IsPointInSprite(double px, double py, SpriteState sp)
    {
        double halfW = sp.Width * 0.5;
        double halfH = sp.Height * 0.5;
        return px >= sp.X - halfW && px <= sp.X + halfW &&
               py >= sp.Y - halfH && py <= sp.Y + halfH;
    }

    private static bool AreTouching(SpriteState a, SpriteState b)
    {
        double halfAW = a.Width * 0.45;
        double halfAH = a.Height * 0.45;
        double halfBW = b.Width * 0.45;
        double halfBH = b.Height * 0.45;
        return Math.Abs(a.X - b.X) < (halfAW + halfBW) && Math.Abs(a.Y - b.Y) < (halfAH + halfBH);
    }

    private void ParseDeclaration(CodeLine line, Dictionary<string, object> target, string prefix)
    {
        var m = Regex.Match(line.Text, @"^([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)(?:\s*:\s*([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ]+))?\s*=\s*(.+)$");
        if (!m.Success)
        {
            Errors.Add($"Linia {line.Number}: Oczekiwano przypisania zmiennej (np. punkty = 0).");
            return;
        }
        string name = m.Groups[1].Value;
        string? declaredType = m.Groups[2].Success ? NormalizeType(m.Groups[2].Value) : null;
        object val = EvalExpr(m.Groups[3].Value, new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase), line.Number);

        if (StrictMode && declaredType == null && !IsBuiltInSpriteOrSceneProp(name))
        {
            Errors.Add($"[Tryb Ścisły] Linia {line.Number}: Zmienna '{name}' wymaga podania typu (np. {name}: liczba = 0).");
            return;
        }

        if (declaredType != null)
        {
            StrictTypes[prefix + name] = declaredType;
            if (!ValidateType(declaredType, val))
            {
                Errors.Add($"[Tryb Ścisły] Linia {line.Number}: Wartość '{FormatVal(val)}' nie pasuje do typu '{declaredType}'.");
                return;
            }
        }

        target[name] = val;
    }

    private static bool IsBuiltInSpriteOrSceneProp(string name)
    {
        string n = name.ToLowerInvariant();
        return n is "tło" or "background" or "obraz" or "image" or "kolor" or "color"
            or "x" or "y" or "rozmiar" or "size" or "szerokość" or "szerokosc" or "width"
            or "wysokość" or "wysokosc" or "height" or "prędkość" or "speed";
    }

    private void ExecuteBlock(List<CodeLine> block, Dictionary<string, object> locals)
    {
        int i = 0;
        while (i < block.Count)
        {
            if (--_stepBudget <= 0)
                throw new Exception("Przekroczono limit operacji w jednej klatce (możliwa nieskończona pętla).");

            var line = block[i];
            string t = line.Text;

            // jeśli / if
            if (Regex.IsMatch(t, @"^(jeśli|if)\s+", RegexOptions.IgnoreCase))
            {
                if (!t.EndsWith(":"))
                    throw new Exception($"Linia {line.Number}: Użyłeś słowa 'jeśli', ale zabrakło dwukropka ':' na końcu.");

                string condExpr = Regex.Replace(t, @"^(jeśli|if)\s+", "", RegexOptions.IgnoreCase);
                condExpr = condExpr.Substring(0, condExpr.Length - 1).Trim();

                var ifBody = CollectBlock(block, ref i, line.Indent);
                List<CodeLine>? elseBody = null;

                if (i < block.Count && block[i].Indent == line.Indent &&
                    Regex.IsMatch(block[i].Text, @"^(inaczej|else)\s*:$", RegexOptions.IgnoreCase))
                {
                    elseBody = CollectBlock(block, ref i, line.Indent);
                }

                bool cond = ToBool(EvalExpr(condExpr, locals, line.Number));
                if (cond) ExecuteBlock(ifBody, locals);
                else if (elseBody != null) ExecuteBlock(elseBody, locals);
                continue;
            }

            // powtarzaj N razy / repeat N times
            var repMatch = Regex.Match(t, @"^(?:powtarzaj|repeat)\s+(.+?)\s+(?:razy|times)\s*:$", RegexOptions.IgnoreCase);
            if (repMatch.Success)
            {
                int times = (int)Math.Clamp(ToDouble(EvalExpr(repMatch.Groups[1].Value, locals, line.Number)), 0, 200);
                var repBody = CollectBlock(block, ref i, line.Indent);
                for (int r = 0; r < times; r++)
                    ExecuteBlock(repBody, locals);
                continue;
            }

            // dla każdego x w lista: / for each x in list: (v1.5)
            var forEachMatch = Regex.Match(t, @"^(?:dla\s+każdego|dla\s+kazdego|for\s+each)\s+([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s+(?:w|in)\s+(.+?)\s*:$", RegexOptions.IgnoreCase);
            if (forEachMatch.Success)
            {
                string varName = forEachMatch.Groups[1].Value;
                object seqObj = EvalExpr(forEachMatch.Groups[2].Value, locals, line.Number);
                var loopBody = CollectBlock(block, ref i, line.Indent);
                if (seqObj is List<object> list)
                {
                    foreach (var item in list.ToList())
                    {
                        locals[varName] = item;
                        ExecuteBlock(loopBody, locals);
                    }
                }
                else
                {
                    throw new Exception($"Linia {line.Number}: Pętla 'dla każdego' wymaga listy.");
                }
                continue;
            }

            // Przypisanie do elementu listy: lista[i] = val lub Gra.lista[i] = val (v1.5)
            var idxAssignMatch = Regex.Match(t, @"^([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+(?:\.[A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)?)\[(.+?)\]\s*=\s*(.+)$");
            if (idxAssignMatch.Success)
            {
                string targetName = idxAssignMatch.Groups[1].Value;
                int index = (int)Math.Round(ToDouble(EvalExpr(idxAssignMatch.Groups[2].Value, locals, line.Number)));
                object rhs = EvalExpr(idxAssignMatch.Groups[3].Value, locals, line.Number);
                object listObj = GetVariable(targetName, locals, line.Number);
                if (listObj is not List<object> list)
                    throw new Exception($"Linia {line.Number}: '{targetName}' nie jest listą.");
                if (index < 0 || index >= list.Count)
                    throw new Exception($"Linia {line.Number}: Indeks {index} poza zakresem listy '{targetName}' (długość: {list.Count}).");
                list[index] = rhs;
                i++;
                continue;
            }

            // Zwykłe przypisanie: a = b, a += b, a -= b
            var assignMatch = Regex.Match(t, @"^([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+(?:\.[A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)?)\s*(\+=|-=|=)\s*(.+)$");
            if (assignMatch.Success)
            {
                string lhs = assignMatch.Groups[1].Value;
                string op = assignMatch.Groups[2].Value;
                object rhs = EvalExpr(assignMatch.Groups[3].Value, locals, line.Number);
                ApplyAssignment(lhs, op, rhs, locals, line.Number);
                i++;
                continue;
            }

            EvalExpr(t, locals, line.Number);
            i++;
        }
    }

    private void ApplyAssignment(string lhs, string op, object rhs, Dictionary<string, object> locals, int lineNum)
    {
        object current = op == "=" ? 0.0 : GetVariable(lhs, locals, lineNum);
        object newVal = op switch
        {
            "+=" => AddValues(current, rhs),
            "-=" => ToDouble(current) - ToDouble(rhs),
            _ => rhs
        };

        if (lhs.Contains('.'))
        {
            var parts = lhs.Split('.');
            string objName = parts[0];
            string propName = parts[1];

            if (StrictTypes.TryGetValue(lhs, out var expectedType) && !ValidateType(expectedType, newVal))
                throw new Exception($"[Tryb Ścisły] Linia {lineNum}: Nie można przypisać '{FormatVal(newVal)}' do '{lhs}' (oczekiwano typu '{expectedType}').");

            if (objName.Equals(SceneName, StringComparison.OrdinalIgnoreCase))
            {
                SceneVars[propName] = newVal;
                if (propName.Equals("tło", StringComparison.OrdinalIgnoreCase) || propName.Equals("background", StringComparison.OrdinalIgnoreCase))
                    Background = newVal?.ToString() ?? "niebo";
                return;
            }
            if (Sprites.TryGetValue(objName, out var sp))
            {
                sp.Props[propName] = newVal;
                return;
            }
            throw new Exception($"Linia {lineNum}: Nie znaleziono obiektu '{objName}'.");
        }
        else
        {
            locals[lhs] = newVal;
        }
    }

    private object GetVariable(string name, Dictionary<string, object> locals, int lineNum)
    {
        if (name.Contains('.'))
        {
            var parts = name.Split('.');
            string objName = parts[0];
            string propName = parts[1];

            if (objName.Equals(SceneName, StringComparison.OrdinalIgnoreCase))
            {
                if (SceneVars.TryGetValue(propName, out var v)) return v;
                return 0.0;
            }
            if (Sprites.TryGetValue(objName, out var sp))
            {
                if (sp.Props.TryGetValue(propName, out var v)) return v;
                if (propName.Equals("speed", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("prędkość", out var s1)) return s1;
                if (propName.Equals("prędkość", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("speed", out var s2)) return s2;
                if (propName.Equals("value", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("wartość", out var v1)) return v1;
                if (propName.Equals("wartość", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("value", out var v2)) return v2;
                if (propName.Equals("size", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("rozmiar", out var r1)) return r1;
                if (propName.Equals("rozmiar", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("size", out var r2)) return r2;
                if (propName.Equals("color", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("kolor", out var c1)) return c1;
                if (propName.Equals("kolor", StringComparison.OrdinalIgnoreCase) && sp.Props.TryGetValue("color", out var c2)) return c2;
                return 0.0;
            }
            throw new Exception($"Linia {lineNum}: Nieznany obiekt '{objName}'.");
        }

        if (locals.TryGetValue(name, out var lv)) return lv;
        if (SceneVars.TryGetValue(name, out var sv)) return sv;

        string lower = name.ToLowerInvariant();
        if (lower is "mysz_x" or "mouse_x") return _mouseX;
        if (lower is "mysz_y" or "mouse_y") return _mouseY;

        string upper = name.ToUpperInvariant();
        if (upper is "LEWO" or "LEFT") return "LEFT";
        if (upper is "PRAWO" or "RIGHT") return "RIGHT";
        if (upper is "GÓRA" or "GORA" or "UP") return "UP";
        if (upper is "DÓŁ" or "DOL" or "DOWN") return "DOWN";
        if (upper is "SPACJA" or "SPACE") return "SPACE";
        if (lower is "prawda" or "true") return true;
        if (lower is "fałsz" or "falsz" or "false") return false;

        throw new Exception($"Linia {lineNum}: Nieznana zmienna '{name}'.");
    }

    private object EvalExpr(string expr, Dictionary<string, object> locals, int lineNum)
    {
        expr = expr.Trim();
        if (string.IsNullOrEmpty(expr)) return 0.0;

        if (expr.StartsWith("(") && expr.EndsWith(")") && IsMatchingOuterParen(expr))
            return EvalExpr(expr.Substring(1, expr.Length - 2), locals, lineNum);

        // Literał listy: [a, b, c] (v1.5)
        if (expr.StartsWith("[") && expr.EndsWith("]") && IsMatchingOuterBracket(expr))
        {
            string inner = expr.Substring(1, expr.Length - 2).Trim();
            var items = new List<object>();
            if (!string.IsNullOrEmpty(inner))
            {
                foreach (var part in SplitArguments(inner))
                    items.Add(EvalExpr(part, locals, lineNum));
            }
            return items;
        }

        int idx = FindTopLevelKeyword(expr, new[] { "lub", "or" });
        if (idx >= 0)
        {
            var (left, right) = SplitAtKeyword(expr, idx);
            return ToBool(EvalExpr(left, locals, lineNum)) || ToBool(EvalExpr(right, locals, lineNum));
        }

        idx = FindTopLevelKeyword(expr, new[] { "oraz", "and" });
        if (idx >= 0)
        {
            var (left, right) = SplitAtKeyword(expr, idx);
            return ToBool(EvalExpr(left, locals, lineNum)) && ToBool(EvalExpr(right, locals, lineNum));
        }

        foreach (var op in new[] { "==", "!=", "<=", ">=", "<", ">" })
        {
            int pos = FindTopLevelOperator(expr, op);
            if (pos >= 0)
            {
                var l = EvalExpr(expr.Substring(0, pos), locals, lineNum);
                var r = EvalExpr(expr.Substring(pos + op.Length), locals, lineNum);
                return CompareValues(l, r, op);
            }
        }

        int addPos = FindTopLevelAddSub(expr);
        if (addPos > 0)
        {
            char op = expr[addPos];
            var l = EvalExpr(expr.Substring(0, addPos), locals, lineNum);
            var r = EvalExpr(expr.Substring(addPos + 1), locals, lineNum);
            return op == '+' ? AddValues(l, r) : ToDouble(l) - ToDouble(r);
        }

        int mulPos = FindTopLevelMulDiv(expr);
        if (mulPos > 0)
        {
            char op = expr[mulPos];
            var l = ToDouble(EvalExpr(expr.Substring(0, mulPos), locals, lineNum));
            var r = ToDouble(EvalExpr(expr.Substring(mulPos + 1), locals, lineNum));
            return op switch
            {
                '*' => l * r,
                '/' => r == 0 ? 0 : l / r,
                '%' => r == 0 ? 0 : l % r,
                _ => 0.0
            };
        }

        if (expr.StartsWith("-"))
            return -ToDouble(EvalExpr(expr.Substring(1), locals, lineNum));

        if (Regex.IsMatch(expr, @"^(nie|not)\s+", RegexOptions.IgnoreCase))
            return !ToBool(EvalExpr(Regex.Replace(expr, @"^(nie|not)\s+", "", RegexOptions.IgnoreCase), locals, lineNum));

        if (expr.StartsWith("\"") && expr.EndsWith("\"") && expr.Length >= 2)
            return expr.Substring(1, expr.Length - 2);

        if (double.TryParse(expr, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
            return num;

        // Indeksowanie listy: lista[i] lub Gra.pytania[i] (v1.5)
        var idxMatch = Regex.Match(expr, @"^([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+(?:\.[A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)?)\[(.+)\]$");
        if (idxMatch.Success && !idxMatch.Groups[2].Value.Contains("]["))
        {
            object target = GetVariable(idxMatch.Groups[1].Value, locals, lineNum);
            int index = (int)Math.Round(ToDouble(EvalExpr(idxMatch.Groups[2].Value, locals, lineNum)));
            if (target is List<object> list)
            {
                if (index < 0 || index >= list.Count)
                    throw new Exception($"Linia {lineNum}: Indeks {index} poza zakresem listy (długość: {list.Count}).");
                return list[index];
            }
            if (target is string str)
            {
                if (index < 0 || index >= str.Length) return "";
                return str[index].ToString();
            }
            throw new Exception($"Linia {lineNum}: Obiekt '{idxMatch.Groups[1].Value}' nie obsługuje indeksowania [i].");
        }

        // Wywołanie funkcji
        var callMatch = Regex.Match(expr, @"^([A-Za-z_ąćęłńóśźżĄĆĘŁŃÓŚŹŻ0-9]+)\s*\((.*)\)$");
        if (callMatch.Success)
        {
            string fn = callMatch.Groups[1].Value;
            string argStr = callMatch.Groups[2].Value.Trim();
            var args = SplitArguments(argStr);
            return InvokeFunction(fn, args, locals, lineNum);
        }

        return GetVariable(expr, locals, lineNum);
    }

    private object InvokeFunction(string name, List<string> rawArgs, Dictionary<string, object> locals, int lineNum)
    {
        string lower = name.ToLowerInvariant();

        if (lower is "losuj" or "random")
        {
            if (rawArgs.Count < 2) throw new Exception($"Linia {lineNum}: Funkcja losuj(min, max) wymaga 2 argumentów.");
            int a = (int)Math.Round(ToDouble(EvalExpr(rawArgs[0], locals, lineNum)));
            int b = (int)Math.Round(ToDouble(EvalExpr(rawArgs[1], locals, lineNum)));
            if (a > b) (a, b) = (b, a);
            return (double)_rng.Next(a, b + 1);
        }

        // Operacje na listach (v1.5)
        if (lower is "dodaj" or "append")
        {
            if (rawArgs.Count < 2) throw new Exception($"Linia {lineNum}: dodaj(lista, element) wymaga 2 argumentów.");
            var listObj = EvalExpr(rawArgs[0], locals, lineNum);
            var item = EvalExpr(rawArgs[1], locals, lineNum);
            if (listObj is not List<object> list) throw new Exception($"Linia {lineNum}: Pierwszy argument dodaj() musi być listą.");
            list.Add(item);
            return (double)list.Count;
        }

        if (lower is "usuń" or "usun" or "remove_at")
        {
            if (rawArgs.Count < 2) throw new Exception($"Linia {lineNum}: usuń(lista, indeks) wymaga 2 argumentów.");
            var listObj = EvalExpr(rawArgs[0], locals, lineNum);
            int idx = (int)Math.Round(ToDouble(EvalExpr(rawArgs[1], locals, lineNum)));
            if (listObj is not List<object> list) throw new Exception($"Linia {lineNum}: Pierwszy argument usuń() musi być listą.");
            if (idx >= 0 && idx < list.Count) list.RemoveAt(idx);
            return (double)list.Count;
        }

        if (lower is "długość" or "dlugosc" or "len")
        {
            if (rawArgs.Count < 1) return 0.0;
            var obj = EvalExpr(rawArgs[0], locals, lineNum);
            if (obj is List<object> list) return (double)list.Count;
            if (obj is string s) return (double)s.Length;
            return 0.0;
        }

        if (lower is "wyczyść" or "wyczysc" or "clear")
        {
            if (rawArgs.Count >= 1 && EvalExpr(rawArgs[0], locals, lineNum) is List<object> list)
                list.Clear();
            return 0.0;
        }

        if (lower is "losuj_z" or "choice")
        {
            if (rawArgs.Count < 1) return "";
            if (EvalExpr(rawArgs[0], locals, lineNum) is List<object> list && list.Count > 0)
                return list[_rng.Next(list.Count)];
            return "";
        }

        // Wczytywanie własnych fiszek (v1.5)
        if (lower is "wczytaj_fiszki" or "load_flashcards")
        {
            string requested = rawArgs.Count >= 1 ? FormatVal(EvalExpr(rawArgs[0], locals, lineNum)) : "";
            return (double)LoadFlashcards(requested, lineNum);
        }

        if (lower is "fiszki_pytania" or "flashcards_questions")
            return new List<object>(_flashQuestions);

        if (lower is "fiszki_odpowiedzi" or "flashcards_answers")
            return new List<object>(_flashAnswers);

        if (lower is "liczba_fiszek" or "flashcards_count")
            return (double)_flashQuestions.Count;

        if (lower is "tekst" or "str")
            return rawArgs.Count < 1 ? "" : FormatVal(EvalExpr(rawArgs[0], locals, lineNum));

        if (lower is "liczba" or "int")
            return rawArgs.Count < 1 ? 0.0 : Math.Truncate(ToDouble(EvalExpr(rawArgs[0], locals, lineNum)));

        if (lower is "klawisz_wciśnięty" or "klawisz_wcisniety" or "key_pressed")
        {
            if (rawArgs.Count < 1) return false;
            string k = FormatVal(EvalExpr(rawArgs[0], locals, lineNum)).ToUpperInvariant();
            return _pressedKeys.Contains(k);
        }

        if (lower is "rysuj_tekst" or "draw_text")
        {
            if (rawArgs.Count < 3) throw new Exception($"Linia {lineNum}: rysuj_tekst wymaga co najmniej 3 argumentów (tekst, x, y).");
            string text = FormatVal(EvalExpr(rawArgs[0], locals, lineNum));
            double x = ToDouble(EvalExpr(rawArgs[1], locals, lineNum));
            double y = ToDouble(EvalExpr(rawArgs[2], locals, lineNum));
            double size = 22;
            string color = "#FFFFFF";

            for (int k = 3; k < rawArgs.Count; k++)
            {
                string a = rawArgs[k].Trim();
                if (a.StartsWith("rozmiar=", StringComparison.OrdinalIgnoreCase) || a.StartsWith("size=", StringComparison.OrdinalIgnoreCase))
                    size = ToDouble(EvalExpr(a.Substring(a.IndexOf('=') + 1), locals, lineNum));
                else if (a.StartsWith("kolor=", StringComparison.OrdinalIgnoreCase) || a.StartsWith("color=", StringComparison.OrdinalIgnoreCase))
                    color = FormatVal(EvalExpr(a.Substring(a.IndexOf('=') + 1), locals, lineNum));
                else if (k == 3)
                    size = ToDouble(EvalExpr(a, locals, lineNum));
                else if (k == 4)
                    color = FormatVal(EvalExpr(a, locals, lineNum));
            }
            DrawCommands.Add(new DrawTextCommand(text, x, y, size, color));
            return 0.0;
        }

        if (lower is "zagraj" or "play")
        {
            if (rawArgs.Count >= 1)
                SoundSynth.Play(FormatVal(EvalExpr(rawArgs[0], locals, lineNum)));
            return 0.0;
        }

        if (lower is "wypisz" or "print")
        {
            if (rawArgs.Count >= 1)
                Logs.Add(FormatVal(EvalExpr(rawArgs[0], locals, lineNum)));
            return 0.0;
        }

        if (lower == "abs" && rawArgs.Count >= 1)
            return Math.Abs(ToDouble(EvalExpr(rawArgs[0], locals, lineNum)));

        if (Functions.TryGetValue(name, out var fnBody))
        {
            ExecuteBlock(fnBody, new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase));
            return 0.0;
        }

        throw new Exception($"Linia {lineNum}: Nieznana funkcja '{name}()'.");
    }

    private int LoadFlashcards(string requestedFile, int lineNum)
    {
        _flashQuestions.Clear();
        _flashAnswers.Clear();

        string? resolvedPath = null;

        try
        {
            // Priorytet 1: jeśli użytkownik wybrał własny plik fiszek w IDE i nazwa jest pusta lub "własne"
            if (!string.IsNullOrEmpty(CustomFlashcardsPath) && File.Exists(CustomFlashcardsPath) &&
                (string.IsNullOrWhiteSpace(requestedFile) || requestedFile.Equals("własne", StringComparison.OrdinalIgnoreCase) || requestedFile.Equals("custom", StringComparison.OrdinalIgnoreCase)))
            {
                resolvedPath = SecurityGuard.ResolveSafeFile(CustomFlashcardsPath, ActiveProjectDir, isImage: false);
            }

            // Priorytet 2: bezpieczne rozwiązanie ścieżki w obrębie katalogu projektu / Fiszki
            if (resolvedPath == null && !string.IsNullOrWhiteSpace(requestedFile))
            {
                resolvedPath = SecurityGuard.ResolveSafeFile(requestedFile, ActiveProjectDir, isImage: false);
            }

            // Priorytet 3: fallback do wybranego w IDE pliku fiszek
            if (resolvedPath == null && !string.IsNullOrEmpty(CustomFlashcardsPath) && File.Exists(CustomFlashcardsPath))
            {
                resolvedPath = SecurityGuard.ResolveSafeFile(CustomFlashcardsPath, ActiveProjectDir, isImage: false);
            }
        }
        catch (SecurityGuard.SecurityException secEx)
        {
            throw new Exception($"[Zabezpieczenie PYC] Linia {lineNum}: {secEx.Message}");
        }

        if (resolvedPath == null)
        {
            var fallback = new[]
            {
                ("SŁOŃCE", "SUN"), ("KSIĘŻYC", "MOON"), ("WODA", "WATER"),
                ("OGIEŃ", "FIRE"), ("KSIĄŻKA", "BOOK"), ("GWIAZDA", "STAR")
            };
            foreach (var (q, a) in fallback)
            {
                _flashQuestions.Add(q);
                _flashAnswers.Add(a);
            }
            Logs.Add($"[Fiszki] Nie znaleziono '{requestedFile}', użyto wbudowanego zestawu ({_flashQuestions.Count} par).");
            return _flashQuestions.Count;
        }

        int lineCount = 0;
        foreach (var raw in File.ReadAllLines(resolvedPath, Encoding.UTF8))
        {
            if (++lineCount > SecurityGuard.MaxFlashcardLines)
                throw new Exception($"[Zabezpieczenie PYC] Linia {lineNum}: Przekroczono limit {SecurityGuard.MaxFlashcardLines} linii w pliku fiszek.");

            string line = raw.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
            char sep = line.Contains(';') ? ';' : (line.Contains('=') ? '=' : '\t');
            var parts = line.Split(sep, 2);
            if (parts.Length == 2)
            {
                string q = parts[0].Trim();
                string a = parts[1].Trim();
                if (!string.IsNullOrEmpty(q) && !string.IsNullOrEmpty(a))
                {
                    _flashQuestions.Add(q);
                    _flashAnswers.Add(a);
                }
            }
        }

        if (_flashQuestions.Count == 0)
            throw new Exception($"Linia {lineNum}: Plik fiszek '{System.IO.Path.GetFileName(resolvedPath)}' nie zawiera poprawnych par (format: Pytanie;Odpowiedź).");

        Logs.Add($"[Fiszki] Wczytano {_flashQuestions.Count} fiszek z: {System.IO.Path.GetFileName(resolvedPath)}");
        return _flashQuestions.Count;
    }

    private static List<CodeLine> CollectBlock(List<CodeLine> lines, ref int idx, int parentIndent)
    {
        var result = new List<CodeLine>();
        idx++;
        while (idx < lines.Count && lines[idx].Indent > parentIndent)
        {
            result.Add(lines[idx]);
            idx++;
        }
        return result;
    }

    private static string StripComment(string line)
    {
        bool inStr = false;
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '"') inStr = !inStr;
            else if (line[i] == '#' && !inStr) return line.Substring(0, i);
        }
        return line;
    }

    private static int CountIndent(string line)
    {
        int count = 0;
        foreach (char c in line)
        {
            if (c == ' ') count++;
            else if (c == '\t') count += 4;
            else break;
        }
        return count;
    }

    private static bool IsMatchingOuterParen(string s)
    {
        int depth = 0;
        bool inStr = false;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '"') inStr = !inStr;
            if (inStr) continue;
            if (s[i] == '(') depth++;
            else if (s[i] == ')')
            {
                depth--;
                if (depth == 0 && i < s.Length - 1) return false;
            }
        }
        return depth == 0;
    }

    private static bool IsMatchingOuterBracket(string s)
    {
        int depth = 0;
        bool inStr = false;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '"') inStr = !inStr;
            if (inStr) continue;
            if (s[i] == '[') depth++;
            else if (s[i] == ']')
            {
                depth--;
                if (depth == 0 && i < s.Length - 1) return false;
            }
        }
        return depth == 0;
    }

    private static int FindTopLevelKeyword(string s, string[] keywords)
    {
        int depth = 0;
        bool inStr = false;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '"') { inStr = !inStr; continue; }
            if (inStr) continue;
            if (s[i] is '(' or '[') depth++;
            else if (s[i] is ')' or ']') depth--;
            else if (depth == 0)
            {
                foreach (var kw in keywords)
                {
                    if (i > 0 && i + kw.Length < s.Length &&
                        char.IsWhiteSpace(s[i - 1]) && char.IsWhiteSpace(s[i + kw.Length]) &&
                        s.Substring(i, kw.Length).Equals(kw, StringComparison.OrdinalIgnoreCase))
                    {
                        return i;
                    }
                }
            }
        }
        return -1;
    }

    private static (string left, string right) SplitAtKeyword(string s, int idx)
    {
        int end = idx;
        while (end < s.Length && !char.IsWhiteSpace(s[end])) end++;
        return (s.Substring(0, idx).Trim(), s.Substring(end).Trim());
    }

    private static int FindTopLevelOperator(string s, string op)
    {
        int depth = 0;
        bool inStr = false;
        for (int i = 0; i <= s.Length - op.Length; i++)
        {
            if (s[i] == '"') { inStr = !inStr; continue; }
            if (inStr) continue;
            if (s[i] is '(' or '[') depth++;
            else if (s[i] is ')' or ']') depth--;
            else if (depth == 0 && s.Substring(i, op.Length) == op)
            {
                if (op is "<" or ">" && i + 1 < s.Length && s[i + 1] == '=') continue;
                return i;
            }
        }
        return -1;
    }

    private static int FindTopLevelAddSub(string s)
    {
        int depth = 0;
        bool inStr = false;
        for (int i = s.Length - 1; i >= 1; i--)
        {
            if (s[i] == '"') { inStr = !inStr; continue; }
            if (inStr) continue;
            if (s[i] is ')' or ']') depth++;
            else if (s[i] is '(' or '[') depth--;
            else if (depth == 0 && (s[i] == '+' || s[i] == '-'))
            {
                string prev = s.Substring(0, i).TrimEnd();
                if (prev.Length == 0) continue;
                char last = prev[^1];
                if ("+-*/%(<>=![,".Contains(last)) continue;
                return i;
            }
        }
        return -1;
    }

    private static int FindTopLevelMulDiv(string s)
    {
        int depth = 0;
        bool inStr = false;
        for (int i = s.Length - 1; i >= 1; i--)
        {
            if (s[i] == '"') { inStr = !inStr; continue; }
            if (inStr) continue;
            if (s[i] is ')' or ']') depth++;
            else if (s[i] is '(' or '[') depth--;
            else if (depth == 0 && (s[i] == '*' || s[i] == '/' || s[i] == '%'))
                return i;
        }
        return -1;
    }

    private static List<string> SplitArguments(string argStr)
    {
        var list = new List<string>();
        if (string.IsNullOrWhiteSpace(argStr)) return list;
        int depth = 0;
        bool inStr = false;
        int start = 0;
        for (int i = 0; i < argStr.Length; i++)
        {
            if (argStr[i] == '"') inStr = !inStr;
            else if (!inStr)
            {
                if (argStr[i] is '(' or '[') depth++;
                else if (argStr[i] is ')' or ']') depth--;
                else if (argStr[i] == ',' && depth == 0)
                {
                    list.Add(argStr.Substring(start, i - start).Trim());
                    start = i + 1;
                }
            }
        }
        list.Add(argStr.Substring(start).Trim());
        return list;
    }

    private static object AddValues(object l, object r)
    {
        if (l is string || r is string)
            return FormatVal(l) + FormatVal(r);
        return ToDouble(l) + ToDouble(r);
    }

    private static bool CompareValues(object l, object r, string op)
    {
        if (l is string || r is string)
        {
            string ls = FormatVal(l);
            string rs = FormatVal(r);
            return op switch
            {
                "==" => ls == rs,
                "!=" => ls != rs,
                _ => false
            };
        }
        double ld = ToDouble(l);
        double rd = ToDouble(r);
        return op switch
        {
            "==" => Math.Abs(ld - rd) < 0.0001,
            "!=" => Math.Abs(ld - rd) >= 0.0001,
            "<" => ld < rd,
            ">" => ld > rd,
            "<=" => ld <= rd,
            ">=" => ld >= rd,
            _ => false
        };
    }

    private static double ToDouble(object v)
    {
        if (v is double d) return d;
        if (v is int i) return i;
        if (v is bool b) return b ? 1.0 : 0.0;
        return double.TryParse(v?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var res) ? res : 0.0;
    }

    private static bool ToBool(object v)
    {
        if (v is bool b) return b;
        if (v is double d) return Math.Abs(d) > 0.0001;
        if (v is string s) return !string.IsNullOrEmpty(s);
        if (v is List<object> list) return list.Count > 0;
        return false;
    }

    public static string FormatVal(object? v)
    {
        if (v == null) return "";
        if (v is double d)
            return Math.Abs(d - Math.Round(d)) < 0.0001
                ? ((long)Math.Round(d)).ToString(CultureInfo.InvariantCulture)
                : d.ToString("0.##", CultureInfo.InvariantCulture);
        if (v is bool b) return b ? "prawda" : "fałsz";
        if (v is List<object> list)
        {
            var preview = list.Take(5).Select(FormatVal);
            string suffix = list.Count > 5 ? $", ... ({list.Count})" : "";
            return "[" + string.Join(", ", preview) + suffix + "]";
        }
        return v.ToString() ?? "";
    }

    private static string NormalizeType(string t) => t.ToLowerInvariant() switch
    {
        "liczba" or "int" => "liczba",
        "ułamek" or "ulamek" or "float" => "ułamek",
        "tekst" or "string" => "tekst",
        "logiczna" or "bool" => "logiczna",
        "lista" or "list" => "lista",
        _ => t.ToLowerInvariant()
    };

    private static bool ValidateType(string expected, object val) => expected switch
    {
        "liczba" => val is double d && Math.Abs(d - Math.Round(d)) < 0.0001,
        "ułamek" => val is double,
        "tekst" => val is string,
        "logiczna" => val is bool,
        "lista" => val is List<object>,
        _ => true
    };
}
