using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace Programator;

public class FlashcardItem
{
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
}

public partial class FlashcardsEditorWindow : Window
{
    public ObservableCollection<FlashcardItem> Items { get; } = new();
    public string? SavedFilePath { get; private set; }
    private string? _currentPath;

    public FlashcardsEditorWindow(string? initialPath = null)
    {
        InitializeComponent();
        GridCards.ItemsSource = Items;

        if (!string.IsNullOrEmpty(initialPath) && File.Exists(initialPath))
        {
            LoadFromFile(initialPath);
        }
        else
        {
            string defaultFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fiszki", "angielski.txt");
            if (File.Exists(defaultFile))
                LoadFromFile(defaultFile);
            else
            {
                Items.Add(new FlashcardItem { Question = "SŁOŃCE", Answer = "SUN" });
                Items.Add(new FlashcardItem { Question = "KSIĄŻKA", Answer = "BOOK" });
            }
        }
    }

    private void LoadFromFile(string path)
    {
        Items.Clear();
        _currentPath = path;
        LblFile.Text = System.IO.Path.GetFileName(path);

        foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
        {
            string line = raw.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
            char sep = line.Contains(';') ? ';' : (line.Contains('=') ? '=' : '\t');
            var parts = line.Split(sep, 2);
            if (parts.Length == 2)
                Items.Add(new FlashcardItem { Question = parts[0].Trim(), Answer = parts[1].Trim() });
        }
    }

    private void BtnOpen_Click(object sender, RoutedEventArgs e)
    {
        string defaultDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fiszki");
        var dlg = new OpenFileDialog
        {
            Filter = "Pliki fiszek (*.txt;*.csv)|*.txt;*.csv|Wszystkie pliki (*.*)|*.*",
            Title = "Otwórz zestaw fiszek",
            InitialDirectory = Directory.Exists(defaultDir) ? defaultDir : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (dlg.ShowDialog() == true)
            LoadFromFile(dlg.FileName);
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var item = new FlashcardItem { Question = "Nowe pytanie", Answer = "Odpowiedź" };
        Items.Add(item);
        GridCards.SelectedItem = item;
        GridCards.ScrollIntoView(item);
    }

    private void BtnRemove_Click(object sender, RoutedEventArgs e)
    {
        if (GridCards.SelectedItem is FlashcardItem item)
            Items.Remove(item);
    }

    private void BtnSaveUse_Click(object sender, RoutedEventArgs e)
    {
        var valid = Items.Where(x => !string.IsNullOrWhiteSpace(x.Question) && !string.IsNullOrWhiteSpace(x.Answer)).ToList();
        if (valid.Count == 0)
        {
            MessageBox.Show("Dodaj co najmniej jedną pełną fiszkę (Pytanie i Odpowiedź).", "Edytor Fiszek", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string defaultDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fiszki");
        Directory.CreateDirectory(defaultDir);

        var dlg = new SaveFileDialog
        {
            Filter = "Plik fiszek (*.txt)|*.txt|Plik CSV (*.csv)|*.csv",
            DefaultExt = ".txt",
            FileName = string.IsNullOrEmpty(_currentPath) ? "moje_fiszki.txt" : System.IO.Path.GetFileName(_currentPath),
            InitialDirectory = defaultDir,
            Title = "Zapisz zestaw fiszek"
        };
        if (dlg.ShowDialog() != true) return;

        var sb = new StringBuilder();
        sb.AppendLine("# Fiszki utworzone w PROGRAMATOR 3.0.0 (PYC 3.0)");
        foreach (var item in valid)
            sb.AppendLine($"{item.Question.Trim()};{item.Answer.Trim()}");

        File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
        SavedFilePath = dlg.FileName;
        DialogResult = true;
        Close();
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();
}
