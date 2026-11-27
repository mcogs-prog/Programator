using System;
using System.IO;
using System.Text;
using System.Windows;

namespace Programator;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        // Tryb 1: uruchomienie z parametrem --play "plik.prog"
        if (e.Args.Length >= 2 && e.Args[0].Equals("--play", StringComparison.OrdinalIgnoreCase) && File.Exists(e.Args[1]))
        {
            string file = e.Args[1];
            string code = File.ReadAllText(file, Encoding.UTF8);
            var player = new PlayerWindow(code, System.IO.Path.GetFileNameWithoutExtension(file), System.IO.Path.GetDirectoryName(file));
            player.Show();
            return;
        }

        // Tryb 2: samodzielna wyeksportowana gra (plik autorun.prog obok Programator.exe)
        string autorunPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "autorun.prog");
        if (e.Args.Length == 0 && File.Exists(autorunPath))
        {
            string code = File.ReadAllText(autorunPath, Encoding.UTF8);
            var player = new PlayerWindow(code, "Moja Gra — PROGRAMATOR 3.0.0", AppDomain.CurrentDomain.BaseDirectory);
            player.Show();
            return;
        }

        // Tryb 3: standardowe IDE (opcjonalnie z plikiem .prog)
        string? startupFile = e.Args.Length > 0 ? e.Args[0] : null;
        var window = new MainWindow(startupFile);
        window.Show();
    }
}
