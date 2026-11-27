using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Programator.Engine;

public static class SecurityGuard
{
    public const long MaxProjectFileBytes = 2 * 1024 * 1024;   // 2 MB max na skrypt PYC
    public const long MaxFlashcardFileBytes = 1 * 1024 * 1024; // 1 MB max na plik fiszek
    public const long MaxImageFileBytes = 8 * 1024 * 1024;     // 8 MB max na grafikę PNG/JPG
    public const int MaxFlashcardLines = 5000;

    private static readonly string[] AllowedFlashcardExts = { ".txt", ".csv" };
    private static readonly string[] AllowedImageExts = { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };

    /// <summary>
    /// Bezpiecznie rozwiązuje ścieżkę do pliku fiszek lub grafiki w obrębie dozwolonych katalogów
    /// (katalog roboczy, katalog projektu, folder aplikacji lub Fiszki/Assets), blokując path traversal (../).
    /// </summary>
    public static string? ResolveSafeFile(string? requested, string? projectDir, bool isImage)
    {
        if (string.IsNullOrWhiteSpace(requested))
            return null;

        string clean = requested.Trim();
        if (clean.Contains('\0'))
            throw new SecurityException("Wykryto niedozwolone znaki w ścieżce pliku.");

        // Zablokuj oczywiste próby wyjścia z katalogu (path traversal)
        var segments = clean.Replace('\\', '/').Split('/');
        if (segments.Any(s => s == ".."))
            throw new SecurityException("Zablokowano próbę dostępu nadrzędnego katalogu ('..') ze względów bezpieczeństwa.");

        string appDir = AppDomain.CurrentDomain.BaseDirectory;
        string[] allowedRoots =
        {
            Environment.CurrentDirectory,
            appDir,
            System.IO.Path.Combine(appDir, "Fiszki"),
            System.IO.Path.Combine(appDir, "Assets"),
            projectDir ?? appDir
        };

        var candidates = new System.Collections.Generic.List<string>();
        if (!System.IO.Path.IsPathRooted(clean))
        {
            if (!string.IsNullOrEmpty(projectDir))
                candidates.Add(System.IO.Path.Combine(projectDir, clean));
            candidates.Add(System.IO.Path.Combine(appDir, isImage ? "Assets" : "Fiszki", clean));
            candidates.Add(System.IO.Path.Combine(appDir, clean));
        }
        else
        {
            candidates.Add(clean);
        }

        foreach (var cand in candidates)
        {
            string full = System.IO.Path.GetFullPath(cand);
            if (!File.Exists(full)) continue;

            if (!IsUnderAllowedRoot(full, allowedRoots))
                throw new SecurityException($"Zablokowano dostęp do pliku poza dozwolonym katalogiem projektu: {System.IO.Path.GetFileName(full)}");

            string ext = System.IO.Path.GetExtension(full).ToLowerInvariant();
            string[] allowedExts = isImage ? AllowedImageExts : AllowedFlashcardExts;
            if (!allowedExts.Contains(ext))
                throw new SecurityException($"Niedozwolone rozszerzenie pliku '{ext}'.");

            var fi = new FileInfo(full);
            long maxBytes = isImage ? MaxImageFileBytes : MaxFlashcardFileBytes;
            if (fi.Length > maxBytes)
                throw new SecurityException($"Plik '{System.IO.Path.GetFileName(full)}' przekracza bezpieczny limit rozmiaru ({maxBytes / (1024 * 1024)} MB).");

            if (isImage && !HasValidImageHeader(full, ext))
                throw new SecurityException($"Plik graficzny '{System.IO.Path.GetFileName(full)}' nie przeszedł weryfikacji nagłówka binarnego.");

            return full;
        }

        return null;
    }

    public static bool ValidateProjectFile(string path, out string reason)
    {
        reason = "";
        if (!File.Exists(path))
        {
            reason = "Plik projektu nie istnieje.";
            return false;
        }
        var fi = new FileInfo(path);
        if (fi.Length > MaxProjectFileBytes)
        {
            reason = "Plik projektu jest zbyt duży (limit: 2 MB).";
            return false;
        }
        return true;
    }

    public static string ComputeSha256Short(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
        byte[] hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash)[..12];
    }

    private static bool IsUnderAllowedRoot(string fullPath, string[] roots)
    {
        string normPath = System.IO.Path.GetFullPath(fullPath).TrimEnd('\\', '/') + "\\";
        foreach (var r in roots)
        {
            if (string.IsNullOrWhiteSpace(r)) continue;
            string normRoot = System.IO.Path.GetFullPath(r).TrimEnd('\\', '/') + "\\";
            if (normPath.StartsWith(normRoot, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private static bool HasValidImageHeader(string path, string ext)
    {
        byte[] hdr = new byte[8];
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        int read = fs.Read(hdr, 0, hdr.Length);
        if (read < 2) return false;

        return ext switch
        {
            ".png" => read >= 8 && hdr[0] == 0x89 && hdr[1] == 0x50 && hdr[2] == 0x4E && hdr[3] == 0x47,
            ".jpg" or ".jpeg" => read >= 3 && hdr[0] == 0xFF && hdr[1] == 0xD8 && hdr[2] == 0xFF,
            ".bmp" => hdr[0] == 0x42 && hdr[1] == 0x4D,
            ".gif" => read >= 6 && hdr[0] == 0x47 && hdr[1] == 0x49 && hdr[2] == 0x46 && hdr[3] == 0x38,
            _ => false
        };
    }

    public sealed class SecurityException : Exception
    {
        public SecurityException(string message) : base(message) { }
    }
}
