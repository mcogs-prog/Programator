using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Programator.Engine;

namespace Programator;

public partial class PlayerWindow : Window
{
    private readonly ProgramatorEngine _engine = new();
    private readonly DispatcherTimer _timer = new();
    private readonly string _sourceCode;
    private readonly bool _strictMode;

    public PlayerWindow(string sourceCode, string title, string? projectDir = null, string? customFlashcards = null, bool strictMode = false)
    {
        InitializeComponent();
        Title = string.IsNullOrWhiteSpace(title) ? "PROGRAMATOR 3.0.0 — Gra" : title;
        _sourceCode = sourceCode;
        _strictMode = strictMode;
        _engine.ActiveProjectDir = projectDir;
        _engine.CustomFlashcardsPath = customFlashcards;

        _timer.Interval = TimeSpan.FromMilliseconds(16);
        _timer.Tick += GameLoop_Tick;

        StartGame();
    }

    private void StartGame()
    {
        _timer.Stop();
        _engine.ClearKeys();
        if (!_engine.Compile(_sourceCode, _strictMode))
        {
            MessageBox.Show(string.Join(Environment.NewLine, _engine.Errors), "Błąd uruchomienia gry", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
            return;
        }
        _timer.Start();
    }

    private void GameLoop_Tick(object? sender, EventArgs e)
    {
        if (!_engine.StepFrame())
        {
            _timer.Stop();
            MessageBox.Show(string.Join(Environment.NewLine, _engine.Errors), "Błąd w trakcie gry", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        SceneRenderer.Render(GameCanvas, _engine);
    }

    private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        Point pos = e.GetPosition(GameCanvas);
        _engine.RegisterClick(pos.X, pos.Y);
    }

    private void GameCanvas_MouseMove(object sender, MouseEventArgs e)
    {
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
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
            return;
        }
        string? mapped = MapKey(e.Key);
        if (mapped != null)
        {
            _engine.SetKey(mapped, true);
            e.Handled = true;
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

    private void Window_Closed(object? sender, EventArgs e)
    {
        _timer.Stop();
    }
}
