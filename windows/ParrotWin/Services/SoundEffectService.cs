using System;
using System.Media;
using System.Threading.Tasks;

namespace ParrotWin.Services
{
    public class SoundEffectService
    {
        public static void PlayStartSound()
        {
            Task.Run(() =>
            {
                try
                {
                    SystemSounds.Asterisk.Play();
                }
                catch
                {
                    Console.Beep(800, 100);
                }
            });
        }

        public static void PlayStopSound()
        {
            Task.Run(() =>
            {
                try
                {
                    SystemSounds.Beep.Play();
                }
                catch
                {
                    Console.Beep(1200, 100);
                }
            });
        }
    }
}
