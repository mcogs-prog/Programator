using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Programator.Engine;

public static class SceneRenderer
{
    public static void Render(Canvas canvas, ProgramatorEngine engine)
    {
        canvas.Width = Math.Clamp(engine.SceneWidth, 200, 1920);
        canvas.Height = Math.Clamp(engine.SceneHeight, 200, 1080);
        canvas.Children.Clear();
        canvas.Background = CreateBackgroundBrush(engine.Background, engine.ActiveProjectDir);

        foreach (var sp in engine.Sprites.Values)
        {
            double w = Math.Clamp(sp.Width, 8, 1200);
            double h = Math.Clamp(sp.Height, 8, 900);
            var container = new Grid { Width = w, Height = h, IsHitTestVisible = false };

            string rawImg = sp.Image.Trim();
            string lowerImg = rawImg.ToLowerInvariant();
            string label = sp.Props.TryGetValue("wartość", out var v1) ? ProgramatorEngine.FormatVal(v1)
                : sp.Props.TryGetValue("value", out var v2) ? ProgramatorEngine.FormatVal(v2)
                : sp.Name;

            // Próba wczytania własnej grafiki PNG/JPG/BMP/GIF przez SecurityGuard
            ImageSource? customImg = TryLoadSafeImage(rawImg, engine.ActiveProjectDir);
            if (customImg != null)
            {
                var imgCtrl = new Image
                {
                    Source = customImg,
                    Width = w,
                    Height = h,
                    Stretch = Stretch.Uniform
                };
                container.Children.Add(imgCtrl);
            }
            else if (lowerImg is "sciana" or "ściana" or "wall" or "mur")
            {
                Brush fillBrush = new SolidColorBrush(Color.FromRgb(71, 85, 105));
                try { fillBrush = (Brush)new BrushConverter().ConvertFromString(sp.Color)!; } catch { }

                var wall = new Border
                {
                    Background = fillBrush,
                    BorderBrush = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
                    BorderThickness = new Thickness(1.5),
                    CornerRadius = new CornerRadius(4)
                };
                container.Children.Add(wall);
            }
            else if (lowerImg is "karta" or "card" or "przycisk" or "button")
            {
                Brush fillBrush = new SolidColorBrush(Color.FromRgb(37, 99, 235));
                try { fillBrush = (Brush)new BrushConverter().ConvertFromString(sp.Color)!; } catch { }

                var card = new Border
                {
                    Background = fillBrush,
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(2.5),
                    CornerRadius = new CornerRadius(14),
                    Padding = new Thickness(10)
                };
                var tb = new TextBlock
                {
                    Text = label,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.ExtraBold,
                    FontSize = label.Length > 10 ? 18 : 24,
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = TextAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                card.Child = tb;
                container.Children.Add(card);
            }
            else if (lowerImg is "liczba" or "number" or "planeta" or "planet")
            {
                var ellipse = new Ellipse
                {
                    Fill = lowerImg.Contains("planet")
                        ? new SolidColorBrush(Color.FromRgb(99, 102, 241))
                        : new SolidColorBrush(Color.FromRgb(245, 158, 11)),
                    Stroke = Brushes.White,
                    StrokeThickness = 2.5
                };
                container.Children.Add(ellipse);

                var tb = new TextBlock
                {
                    Text = label,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.ExtraBold,
                    FontSize = label.Length > 3 ? 13 : 20,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                container.Children.Add(tb);
            }
            else
            {
                string emoji = lowerImg switch
                {
                    "koszyk" or "basket" => "🧺",
                    "rakieta" or "rocket" => "🚀",
                    "gwiazda" or "star" => "⭐",
                    "gracz" or "player" => "🤖",
                    "pilka" or "ball" => "⚽",
                    "klucz" or "key" => "🔑",
                    "skarb" or "treasure" => "💎",
                    "meta" or "drzwi" or "goal" or "door" => "🏁",
                    "duch" or "ghost" => "👻",
                    "smok" or "dragon" => "🐉",
                    "bomba" or "bomb" => "💣",
                    "portal" => "🌀",
                    "serce" or "heart" => "❤️",
                    _ => "🟦"
                };

                var tb = new TextBlock
                {
                    Text = emoji,
                    Foreground = Brushes.White,
                    FontFamily = new FontFamily("Segoe UI Emoji"),
                    FontSize = Math.Clamp(Math.Min(w, h) * 0.72, 10, 220),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                container.Children.Add(tb);
            }

            Canvas.SetLeft(container, sp.X - w / 2.0);
            Canvas.SetTop(container, sp.Y - h / 2.0);
            canvas.Children.Add(container);
        }

        foreach (var cmd in engine.DrawCommands)
        {
            Brush brush = Brushes.White;
            try { brush = (Brush)new BrushConverter().ConvertFromString(cmd.Color)!; } catch { }

            var tb = new TextBlock
            {
                Text = cmd.Text,
                FontSize = Math.Clamp(cmd.Size, 8, 140),
                FontWeight = FontWeights.Bold,
                Foreground = brush,
                IsHitTestVisible = false
            };
            Canvas.SetLeft(tb, cmd.X);
            Canvas.SetTop(tb, cmd.Y);
            canvas.Children.Add(tb);
        }
    }

    private static ImageSource? TryLoadSafeImage(string imgName, string? projectDir)
    {
        string ext = System.IO.Path.GetExtension(imgName).ToLowerInvariant();
        if (ext is not (".png" or ".jpg" or ".jpeg" or ".bmp" or ".gif"))
            return null;

        try
        {
            string? safePath = SecurityGuard.ResolveSafeFile(imgName, projectDir, isImage: true);
            if (safePath == null) return null;

            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(safePath, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch
        {
            return null;
        }
    }

    public static Brush CreateBackgroundBrush(string bg, string? projectDir = null)
    {
        string trimmed = (bg ?? "").Trim();
        ImageSource? bgImg = TryLoadSafeImage(trimmed, projectDir);
        if (bgImg != null)
            return new ImageBrush(bgImg) { Stretch = Stretch.Fill };

        string key = trimmed.ToLowerInvariant().Replace(".png", "").Replace(".jpg", "");
        if (key.Contains("niebo") || key.Contains("sky"))
            return new LinearGradientBrush(Color.FromRgb(14, 116, 144), Color.FromRgb(30, 58, 138), 90);
        if (key.Contains("kosmos") || key.Contains("space"))
            return new LinearGradientBrush(Color.FromRgb(15, 23, 42), Color.FromRgb(49, 46, 129), 90);
        if (key.Contains("łąka") || key.Contains("laka") || key.Contains("grass"))
            return new LinearGradientBrush(Color.FromRgb(22, 101, 52), Color.FromRgb(20, 83, 45), 90);
        if (key.Contains("zamek") || key.Contains("castle") || key.Contains("labirynt"))
            return new LinearGradientBrush(Color.FromRgb(15, 23, 42), Color.FromRgb(30, 41, 59), 90);
        try
        {
            return (Brush)new BrushConverter().ConvertFromString(trimmed)!;
        }
        catch
        {
            return new SolidColorBrush(Color.FromRgb(15, 23, 42));
        }
    }
}
