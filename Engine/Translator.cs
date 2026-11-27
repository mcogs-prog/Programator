using System.Collections.Generic;
using System.Text;

namespace Programator.Engine;

public static class Translator
{
    private static readonly (string Pl, string En)[] Pairs =
    {
        ("scena", "scene"),
        ("duszek", "sprite"),
        ("funkcja", "func"),
        ("klatka", "frame"),
        ("jeśli", "if"),
        ("inaczej", "else"),
        ("powtarzaj", "repeat"),
        ("razy", "times"),
        ("dla", "for"),
        ("każdego", "each"),
        ("w", "in"),
        ("gdy", "when"),
        ("dotknie", "touches"),
        ("kliknięto", "clicked"),
        ("oraz", "and"),
        ("lub", "or"),
        ("nie", "not"),
        ("prawda", "true"),
        ("fałsz", "false"),
        ("liczba", "int"),
        ("ułamek", "float"),
        ("tekst", "string"),
        ("logiczna", "bool"),
        ("lista", "list"),
        ("klawisz_wciśnięty", "key_pressed"),
        ("rysuj_tekst", "draw_text"),
        ("losuj", "random"),
        ("losuj_z", "choice"),
        ("dodaj", "append"),
        ("usuń", "remove_at"),
        ("długość", "len"),
        ("wyczyść", "clear"),
        ("wczytaj_fiszki", "load_flashcards"),
        ("fiszki_pytania", "flashcards_questions"),
        ("fiszki_odpowiedzi", "flashcards_answers"),
        ("liczba_fiszek", "flashcards_count"),
        ("mysz_x", "mouse_x"),
        ("mysz_y", "mouse_y"),
        ("zagraj", "play"),
        ("wypisz", "print"),
        ("tło", "background"),
        ("obraz", "image"),
        ("prędkość", "speed"),
        ("rozmiar", "size"),
        ("szerokość", "width"),
        ("wysokość", "height"),
        ("kolor", "color"),
        ("wartość", "value"),
        ("LEWO", "LEFT"),
        ("PRAWO", "RIGHT"),
        ("GÓRA", "UP"),
        ("DÓŁ", "DOWN"),
        ("SPACJA", "SPACE")
    };

    public static string TranslateCode(string code, bool toEnglish)
    {
        var map = new Dictionary<string, string>();
        foreach (var (pl, en) in Pairs)
        {
            if (toEnglish) map[pl] = en;
            else map[en] = pl;
        }

        var lines = code.Replace("\r\n", "\n").Split('\n');
        var result = new StringBuilder();

        for (int i = 0; i < lines.Length; i++)
        {
            result.Append(TranslateLine(lines[i], map));
            if (i < lines.Length - 1) result.Append("\r\n");
        }
        return result.ToString();
    }

    private static string TranslateLine(string line, Dictionary<string, string> map)
    {
        var sb = new StringBuilder();
        int i = 0;
        while (i < line.Length)
        {
            if (line[i] == '#')
            {
                sb.Append(line.Substring(i));
                break;
            }
            if (line[i] == '"')
            {
                int start = i++;
                while (i < line.Length && line[i] != '"')
                {
                    if (line[i] == '\\' && i + 1 < line.Length) i++;
                    i++;
                }
                if (i < line.Length) i++;
                sb.Append(line.Substring(start, i - start));
                continue;
            }
            if (char.IsLetter(line[i]) || line[i] == '_')
            {
                int start = i;
                while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '_')) i++;
                string word = line.Substring(start, i - start);
                sb.Append(map.TryGetValue(word, out var replacement) ? replacement : word);
                continue;
            }
            sb.Append(line[i++]);
        }
        return sb.ToString();
    }
}
