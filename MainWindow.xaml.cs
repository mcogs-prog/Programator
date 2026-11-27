using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;
using Programator.Engine;

namespace Programator;

public partial class MainWindow : Window
{
    private readonly ProgramatorEngine _engine = new();
    private readonly DispatcherTimer _timer = new();
    private bool _isRunning;
    private bool _isEnglish;
    private bool _isDarkTheme = true;
    private bool _strictMode;
    private string? _currentFilePath;
    private int _frameCounter;

    public MainWindow(string? startupFile = null)
    {
        InitializeComponent();

        _timer.Interval = TimeSpan.FromMilliseconds(16);
        _timer.Tick += GameLoop_Tick;

        foreach (var name in SampleGames.Games.Keys)
            CmbGames.Items.Add(name);

        if (!string.IsNullOrEmpty(startupFile) && File.Exists(startupFile))
        {
            _currentFilePath = startupFile;
            _engine.ActiveProjectDir = System.IO.Path.GetDirectoryName(startupFile);
            TxtCode.Text = File.ReadAllText(startupFile, Encoding.UTF8);
            LblFile.Text = $"Plik: {System.IO.Path.GetFileName(startupFile)}";
        }
        else
        {
            CmbGames.SelectedIndex = 0;
        }

        UpdateLineNumbers();
        LogInfo("PROGRAMATOR 3.0.0 gotowy! Kliknij ▶ URUCHOM (F5), aby zagrać.");
    }

    private void BtnRun_Click(object sender, RoutedEventArgs e) => StartGame();

    private void BtnStop_Click(object sender, RoutedEventArgs e) => StopGame();
    private void BtnPlayer_Click(object sender, RoutedEventArgs e)
    {
        StopGame();
        string title = _currentFilePath != null
            ? System.IO.Path.GetFileNameWithoutExtension(_currentFilePath)
            : (CmbGames.SelectedItem?.ToString() ?? "Moja Gra");
        var player = new PlayerWindow(TxtCode.Text, title, _engine.ActiveProjectDir, _engine.CustomFlashcardsPath, _strictMode);
        player.Show();
    }

    private void BtnExport_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Title = "Wybierz nazwę i folder dla samodzielnej gry Windows",
            FileName = "MojaGra",
            Filter = "Folder gry Windows (*.exe)|*.exe"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            string gameName = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);
            string parentDir = System.IO.Path.GetDirectoryName(dlg.FileName) ?? Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string exportDir = System.IO.Path.Combine(parentDir, gameName + "_Windows");
            Directory.CreateDirectory(exportDir);

            // Zapisz kod gry jako autorun.prog (Programator.exe uruchomi go automatycznie w Trybie Gracza!)
            File.WriteAllText(System.IO.Path.Combine(exportDir, "autorun.prog"), TxtCode.Text, Encoding.UTF8);

            // Skopiuj pliki uruchomieniowe z folderu aplikacji
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            foreach (var file in Directory.GetFiles(appDir))
            {
                string fn = System.IO.Path.GetFileName(file);
                if (fn.Equals("autorun.prog", StringComparison.OrdinalIgnoreCase)) continue;
                File.Copy(file, System.IO.Path.Combine(exportDir, fn), true);
            }

            // Skopiuj folder Fiszki jeśli istnieje
            string srcFiszki = System.IO.Path.Combine(appDir, "Fiszki");
            if (Directory.Exists(srcFiszki))
            {
                string dstFiszki = System.IO.Path.Combine(exportDir, "Fiszki");
                Directory.CreateDirectory(dstFiszki);
                foreach (var f in Directory.GetFiles(srcFiszki))
                    File.Copy(f, System.IO.Path.Combine(dstFiszki, System.IO.Path.GetFileName(f)), true);
            }

            // Skopiuj niestandardowy plik fiszek jeśli wybrano
            if (!string.IsNullOrEmpty(_engine.CustomFlashcardsPath) && File.Exists(_engine.CustomFlashcardsPath))
            {
                string dstCustom = System.IO.Path.Combine(exportDir, System.IO.Path.GetFileName(_engine.CustomFlashcardsPath));
                File.Copy(_engine.CustomFlashcardsPath, dstCustom, true);
            }

            LogInfo($"Wyeksportowano samodzielną grę Windows do: {exportDir}");
            var res = MessageBox.Show(
                $"Gra została wyeksportowana!\n\nFolder: {exportDir}\nAby uruchomić grę bez edytora, kliknij Programator.exe w tym folderze.\n\nOtworzyć folder teraz?",
                "Eksport gry Windows — Gotowe",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (res == MessageBoxResult.Yes)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = exportDir,
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Błąd eksportu: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }



    private void BtnExportHtml_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Title = "Eksportuj grę PYC 3.0 do jednego pliku HTML",
            Filter = "Strona HTML (*.html)|*.html",
            DefaultExt = ".html",
            FileName = "moja_gra_pyc.html"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            string title = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);
            HtmlExporter.ExportToHtml(TxtCode.Text, title, dlg.FileName, _engine.CustomFlashcardsPath);
            LogInfo($"Wyeksportowano grę HTML: {dlg.FileName}");
            var res = MessageBox.Show(
                $"Gra została wyeksportowana do jednego pliku HTML!\n\nPlik: {dlg.FileName}\nMożesz go otworzyć w dowolnej przeglądarce lub wysłać na telefon.\n\nOtworzyć w przeglądarce teraz?",
                "Eksport HTML — Gotowe",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);
            if (res == MessageBoxResult.Yes)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = dlg.FileName,
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Błąd eksportu HTML: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void StartGame()
    {
        StopGame();
        _engine.ClearKeys();
        TxtConsole.Text = "";

        bool ok = _engine.Compile(TxtCode.Text, _strictMode);
        if (!ok)
        {
            TxtConsole.Foreground = new SolidColorBrush(Color.FromRgb(248, 113, 113));
            TxtConsole.Text = string.Join(Environment.NewLine, _engine.Errors);
            LblStatus.Text = "Błąd w kodzie";
            LblStatus.Foreground = new SolidColorBrush(Color.FromRgb(248, 113, 113));
            return;
        }

        _isRunning = true;
        _frameCounter = 0;
        LblStatus.Text = _strictMode ? "Działa (Tryb Ścisły)" : "Działa (60 FPS)";
        LblStatus.Foreground = new SolidColorBrush(Color.FromRgb(74, 222, 128));
        if (_engine.Logs.Count > 0)
            LogInfo(string.Join(Environment.NewLine, _engine.Logs));
        else
            LogInfo("Program uruchomiony! Steruj klawiaturą lub klikaj duszki myszą.");

        _timer.Start();
        Keyboard.ClearFocus();
    }

    private void StopGame()
    {
        _timer.Stop();
        _isRunning = false;
        _engine.ClearKeys();
        LblStatus.Text = "Zatrzymano";
        LblStatus.Foreground = new SolidColorBrush(Color.FromRgb(251, 191, 36));
    }

    private void GameLoop_Tick(object? sender, EventArgs e)
    {
        if (!_isRunning) return;

        if (!_engine.StepFrame())
        {
            StopGame();
            TxtConsole.Foreground = new SolidColorBrush(Color.FromRgb(248, 113, 113));
            TxtConsole.Text = string.Join(Environment.NewLine, _engine.Errors);
            return;
        }

        RenderScene();

        if (_engine.Logs.Count > 0)
        {
            TxtConsole.Foreground = new SolidColorBrush(Color.FromRgb(74, 222, 128));
            TxtConsole.Text = string.Join(Environment.NewLine, _engine.Logs.TakeLast(10));
        }

        if (++_frameCounter % 6 == 0)
        {
            LstMemory.Items.Clear();
            foreach (var kv in _engine.GetMemorySnapshot())
                LstMemory.Items.Add($"{kv.Key} = {kv.Value}");
        }
    }

    private void RenderScene() => SceneRenderer.Render(GameCanvas, _engine);

    private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!_isRunning) return;
        Point pos = e.GetPosition(GameCanvas);
        _engine.RegisterClick(pos.X, pos.Y);
        Keyboard.ClearFocus();
    }

    private void GameCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isRunning) return;
        Point pos = e.GetPosition(GameCanvas);
        _engine.SetMousePos(pos.X, pos.Y);
    }


    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5)
        {
            StartGame();
            e.Handled = true;
            return;
        }

        if (_isRunning && !TxtCode.IsKeyboardFocused)
        {
            string? mapped = MapKey(e.Key);
            if (mapped != null)
            {
                _engine.SetKey(mapped, true);
                e.Handled = true;
            }
        }
    }

    private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
    {
        string? mapped = MapKey(e.Key);
        if (mapped != null)
            _engine.SetKey(mapped, false);
    }

    private static string? MapKey(Key k) => k switch
    {
        Key.Left or Key.A => "LEFT",
        Key.Right or Key.D => "RIGHT",
        Key.Up or Key.W => "UP",
        Key.Down or Key.S => "DOWN",
        Key.Space => "SPACE",
        _ => null
    };

    private void TouchKey_Down(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string key)
            _engine.SetKey(key, true);
    }

    private void TouchKey_Up(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string key)
            _engine.SetKey(key, false);
    }

    private void BtnFlashcards_Click(object sender, RoutedEventArgs e)
    {
        var editor = new FlashcardsEditorWindow(_engine.CustomFlashcardsPath) { Owner = this };
        if (editor.ShowDialog() == true && !string.IsNullOrEmpty(editor.SavedFilePath))
        {
            _engine.CustomFlashcardsPath = editor.SavedFilePath;
            string fname = System.IO.Path.GetFileName(editor.SavedFilePath);
            BtnFlashcards.Content = $"📚 {fname}";

            TxtCode.Text = System.Text.RegularExpressions.Regex.Replace(
                TxtCode.Text,
                @"(wczytaj_fiszki|load_flashcards)\s*\(\s*""[^""]*""\s*\)",
                $"$1(\"{editor.SavedFilePath.Replace("\\", "/")}\")");

            LogInfo($"Zapisano i podpięto fiszki: {fname}. Kliknij ▶ URUCHOM (F5)!");
        }
    }

    private void CmbGames_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CmbGames.SelectedItem is string name && SampleGames.Games.TryGetValue(name, out var code))
        {
            StopGame();
            TxtCode.Text = _isEnglish ? Translator.TranslateCode(code, true) : code;
            _currentFilePath = null;
            LblFile.Text = $"Szablon: {name}";
        }
    }

    private void CmbLevel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ColBlocks == null || PanelBlocks == null) return;
        int idx = CmbLevel.SelectedIndex;
        if (idx == 0)
        {
            ColBlocks.Width = new GridLength(230);
            PanelBlocks.Visibility = Visibility.Visible;
            _strictMode = false;
            LblDebugHeader.Text = "PODGLĄD PAMIĘCI NA ŻYWO (ZMIENNE, LISTY, MYSZ)";
        }
        else if (idx == 1)
        {
            ColBlocks.Width = new GridLength(0);
            PanelBlocks.Visibility = Visibility.Collapsed;
            _strictMode = false;
            LblDebugHeader.Text = "PODGLĄD PAMIĘCI NA ŻYWO (ZMIENNE, LISTY, MYSZ)";
        }
        else
        {
            ColBlocks.Width = new GridLength(0);
            PanelBlocks.Visibility = Visibility.Collapsed;
            _strictMode = true;
            LblDebugHeader.Text = "DEBUGGER PAMIĘCI — TRYB ŚCISŁY C-LIKE AKTYWNY";
        }
    }

    private void InsertBlock_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string snippet)
        {
            string formatted = snippet.Replace("\\n", Environment.NewLine);
            if (_isEnglish) formatted = Translator.TranslateCode(formatted, true);

            int caret = TxtCode.CaretIndex;
            TxtCode.Text = TxtCode.Text.Insert(caret, formatted);
            TxtCode.CaretIndex = caret + formatted.Length;
            TxtCode.Focus();
        }
    }

    private void BtnLang_Click(object sender, RoutedEventArgs e)
    {
        _isEnglish = !_isEnglish;
        TxtCode.Text = Translator.TranslateCode(TxtCode.Text, _isEnglish);
        BtnLang.Content = _isEnglish ? "EN" : "PL";
    }


    private void BtnGuide_Click(object sender, RoutedEventArgs e)
    {
        string guidePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PROGRAMATOR_Poradnik.txt");
        if (File.Exists(guidePath))
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = guidePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się otworzyć poradnika: {ex.Message}", "Poradnik", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        else
        {
            MessageBox.Show("Nie znaleziono pliku PROGRAMATOR_Poradnik.txt w folderze aplikacji.", "Poradnik", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void BtnTheme_Click(object sender, RoutedEventArgs e)
    {
        _isDarkTheme = !_isDarkTheme;
        var res = Application.Current.Resources;
        if (_isDarkTheme)
        {
            res["BgPrimary"] = new SolidColorBrush(Color.FromRgb(15, 23, 42));
            res["BgSecondary"] = new SolidColorBrush(Color.FromRgb(30, 41, 59));
            res["BgEditor"] = new SolidColorBrush(Color.FromRgb(11, 17, 32));
            res["BorderBrushMain"] = new SolidColorBrush(Color.FromRgb(51, 65, 85));
            res["TextPrimary"] = new SolidColorBrush(Color.FromRgb(248, 250, 252));
            res["TextSecondary"] = new SolidColorBrush(Color.FromRgb(148, 163, 184));
            BtnTheme.Content = "🌙";
        }
        else
        {
            res["BgPrimary"] = new SolidColorBrush(Color.FromRgb(241, 245, 249));
            res["BgSecondary"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
            res["BgEditor"] = new SolidColorBrush(Color.FromRgb(248, 250, 252));
            res["BorderBrushMain"] = new SolidColorBrush(Color.FromRgb(203, 213, 225));
            res["TextPrimary"] = new SolidColorBrush(Color.FromRgb(15, 23, 42));
            res["TextSecondary"] = new SolidColorBrush(Color.FromRgb(71, 85, 105));
            BtnTheme.Content = "☀";
        }
    }

    private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        StopGame();
        _currentFilePath = null;
        string template = @"# Nowy projekt PROGRAMATOR 3.0.0

scena Gra (800, 560):
    tło = ""niebo""
    punkty: liczba = 0
    słowa: lista = [""Start"", ""Klikaj"", ""Super""]

duszek Przycisk:
    obraz = ""karta""
    kolor = ""#2563EB""
    x = 400
    y = 280
    szerokość = 220
    wysokość = 90
    wartość: tekst = ""KLIKNIJ MNIE""

start:
    zagraj(""start.wav"")

klatka:
    rysuj_tekst(""Kliknięcia: "" + Gra.punkty, 24, 20, rozmiar=28)

gdy kliknięto Przycisk:
    Gra.punkty += 1
    Przycisk.wartość = losuj_z(Gra.słowa)
    zagraj(""klik.wav"")
";
        TxtCode.Text = _isEnglish ? Translator.TranslateCode(template, true) : template;
        LblFile.Text = "Plik: (nowy projekt)";
    }

    private void BtnOpen_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Pliki PYC / PROGRAMATOR (*.pyc;*.prog)|*.pyc;*.prog|Wszystkie pliki (*.*)|*.*",
            Title = "Otwórz projekt PROGRAMATOR"
        };
        if (dlg.ShowDialog() == true)
        {
            if (!SecurityGuard.ValidateProjectFile(dlg.FileName, out string reason))
            {
                MessageBox.Show(reason, "Zabezpieczenie PYC", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            StopGame();
            _currentFilePath = dlg.FileName;
            _engine.ActiveProjectDir = System.IO.Path.GetDirectoryName(dlg.FileName);
            string loaded = File.ReadAllText(dlg.FileName, Encoding.UTF8);
            TxtCode.Text = loaded;
            string hash = SecurityGuard.ComputeSha256Short(loaded);
            LblFile.Text = $"Plik: {System.IO.Path.GetFileName(dlg.FileName)} [SHA:{hash}]";
            LogInfo($"Wczytano projekt (SHA-256: {hash}). Zweryfikowano rozmiar i ścieżkę.");
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Pliki PYC (*.pyc)|*.pyc|Pliki PROGRAMATOR (*.prog)|*.prog",
                DefaultExt = ".pyc",
                FileName = "moja_gra.pyc",
                Title = "Zapisz projekt PROGRAMATOR"
            };
            if (dlg.ShowDialog() != true) return;
            _currentFilePath = dlg.FileName;
        }
        File.WriteAllText(_currentFilePath, TxtCode.Text, Encoding.UTF8);
        _engine.ActiveProjectDir = System.IO.Path.GetDirectoryName(_currentFilePath);
        LblFile.Text = $"Plik: {System.IO.Path.GetFileName(_currentFilePath)} (zapisano)";
        LogInfo($"Zapisano projekt: {_currentFilePath}");
    }

    private void TxtCode_TextChanged(object sender, TextChangedEventArgs e) => UpdateLineNumbers();

    private void TxtCode_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        TxtLineNumbers.ScrollToVerticalOffset(e.VerticalOffset);
    }

    private void UpdateLineNumbers()
    {
        if (TxtLineNumbers == null || TxtCode == null) return;
        int lines = Math.Max(1, TxtCode.Text.Split('\n').Length);
        var sb = new StringBuilder();
        for (int i = 1; i <= lines; i++) sb.AppendLine(i.ToString());
        TxtLineNumbers.Text = sb.ToString();
    }

    private void LogInfo(string msg)
    {
        TxtConsole.Foreground = new SolidColorBrush(Color.FromRgb(74, 222, 128));
        TxtConsole.Text = msg;
    }
}
