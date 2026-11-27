using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Programator.Engine;

public static class SoundSynth
{
    private const uint SND_ASYNC = 0x0001;
    private const uint SND_MEMORY = 0x0004;
    private const uint SND_NODEFAULT = 0x0002;

    private static GCHandle _pinnedHandle;
    private static readonly object _lock = new();

    [DllImport("winmm.dll", SetLastError = true)]
    private static extern bool PlaySound(IntPtr pszSound, IntPtr hmod, uint fdwSound);

    public static void Play(string name)
    {
        string key = name.ToLowerInvariant().Replace(".wav", "").Trim();
        byte[] wav = key switch
        {
            "sukces" or "success" or "dobrze" => GenerateMelody(new[] { (523.25, 75), (659.25, 75), (783.99, 130) }),
            "błąd" or "blad" or "error" => GenerateMelody(new[] { (240.0, 100), (180.0, 160) }),
            "moneta" or "coin" or "gwiazda" => GenerateMelody(new[] { (880.0, 55), (1174.66, 110) }),
            "klik" or "click" => GenerateMelody(new[] { (720.0, 35) }),
            "start" => GenerateMelody(new[] { (440.0, 65), (554.37, 65), (659.25, 100) }),
            _ => GenerateMelody(new[] { (600.0, 55) })
        };

        lock (_lock)
        {
            try
            {
                PlaySound(IntPtr.Zero, IntPtr.Zero, 0);
                if (_pinnedHandle.IsAllocated)
                    _pinnedHandle.Free();

                _pinnedHandle = GCHandle.Alloc(wav, GCHandleType.Pinned);
                PlaySound(_pinnedHandle.AddrOfPinnedObject(), IntPtr.Zero, SND_MEMORY | SND_ASYNC | SND_NODEFAULT);
            }
            catch
            {
                // Ignoruj brak urządzenia audio
            }
        }
    }

    private static byte[] GenerateMelody((double freq, int ms)[] notes)
    {
        const int sampleRate = 22050;
        const short bitsPerSample = 16;
        const short channels = 1;

        int totalSamples = 0;
        foreach (var n in notes)
            totalSamples += (int)(sampleRate * (n.ms / 1000.0));

        int dataSize = totalSamples * channels * (bitsPerSample / 8);
        using var ms = new MemoryStream(44 + dataSize);
        using var bw = new BinaryWriter(ms);

        bw.Write(Encoding.ASCII.GetBytes("RIFF"));
        bw.Write(36 + dataSize);
        bw.Write(Encoding.ASCII.GetBytes("WAVE"));
        bw.Write(Encoding.ASCII.GetBytes("fmt "));
        bw.Write(16);
        bw.Write((short)1);
        bw.Write(channels);
        bw.Write(sampleRate);
        bw.Write(sampleRate * channels * (bitsPerSample / 8));
        bw.Write((short)(channels * (bitsPerSample / 8)));
        bw.Write(bitsPerSample);
        bw.Write(Encoding.ASCII.GetBytes("data"));
        bw.Write(dataSize);

        foreach (var (freq, durMs) in notes)
        {
            int count = (int)(sampleRate * (durMs / 1000.0));
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / sampleRate;
                double env = 1.0;
                if (i < 100) env = i / 100.0;
                else if (i > count - 200) env = Math.Max(0, (count - i) / 200.0);

                double sample = Math.Sin(2.0 * Math.PI * freq * t) * 0.35 * env;
                short pcm = (short)(sample * short.MaxValue);
                bw.Write(pcm);
            }
        }

        return ms.ToArray();
    }
}
