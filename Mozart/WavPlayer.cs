using System;
using System.IO;
using System.Threading;

#if WINDOWS
using System.Media;
#endif

namespace Mozart
{
    internal static class WavPlayer
    {
        public static void PlayWav(string path, string description)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                return;
            }
#if WINDOWS
            Console.WriteLine($"Playing: {description}");
            using var player = new SoundPlayer(path);
            player.PlaySync();
            Thread.Sleep(100);
#else
            Console.WriteLine("Audio playback is only supported on Windows.");
#endif
        }
    }
}