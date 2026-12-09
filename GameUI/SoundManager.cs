using System;
using System.IO;
using System.Reflection;
using WMPLib;

namespace GameUI
{
    public static class SoundManager
    {
        private static WindowsMediaPlayer bgPlayer;
        public static bool IsMuted { get; private set; } = false;

        public static void ToggleMute()
        {
            IsMuted = !IsMuted;
            try
            {
                if (bgPlayer != null)
                {
                    bgPlayer.settings.mute = IsMuted;
                    if (!IsMuted && bgPlayer.playState != WMPPlayState.wmppsPlaying)
                        bgPlayer.controls.play();
                }
            }
            catch { }
        }

        public static void PlayJump() => PlayEffect("jump.mp3");
        public static void PlayCoin() => PlayEffect("coin.mp3");
        public static void PlayDie() => PlayEffect("die.mp3");

        public static void PlayBackground()
        {
            try
            {
                string path = ExtractResourceToTemp("bg.mp3");
                if (path == null) return;

                if (bgPlayer == null)
                {
                    bgPlayer = new WindowsMediaPlayer();
                    bgPlayer.settings.setMode("loop", true);
                    bgPlayer.settings.volume = 45;
                }

                bgPlayer.settings.mute = IsMuted;
                bgPlayer.URL = path;
                if (!IsMuted) bgPlayer.controls.play();
            }
            catch { }
        }

        public static void StopBackground()
        {
            try { bgPlayer?.controls.stop(); } catch { }
        }

        private static void PlayEffect(string fileName)
        {
            if (IsMuted) return;
            try
            {
                string path = ExtractResourceToTemp(fileName);
                if (path == null) return;

                WindowsMediaPlayer sfx = new WindowsMediaPlayer();
                sfx.settings.volume = 90;
                sfx.URL = path;
                sfx.controls.play();
            }
            catch { }
        }

        private static string ExtractResourceToTemp(string fileName)
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "MarioGame_" + fileName);
            if (!File.Exists(tempPath))
            {
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = $"GameUI.Sounds.{fileName}";
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream == null) return null;
                    using (FileStream fs = new FileStream(tempPath, FileMode.Create))
                    {
                        stream.CopyTo(fs);
                    }
                }
            }
            return tempPath;
        }
    }
}