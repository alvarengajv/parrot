using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;

namespace ParrotWin.Services
{
    public class TextInjectorService
    {
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const byte VK_CONTROL = 0x11;
        private const byte VK_V = 0x56;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        public async Task InjectTextAsync(string text, bool restorePreviousClipboard = true)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            IDataObject? previousClipboardData = null;

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                if (restorePreviousClipboard)
                {
                    try
                    {
                        previousClipboardData = Clipboard.GetDataObject();
                    }
                    catch
                    {
                        previousClipboardData = null;
                    }
                }

                try
                {
                    Clipboard.SetText(text);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao copiar para clipboard: {ex.Message}");
                    return;
                }
            });

            // Pequeno delay para garantir que o clipboard atualizou
            await Task.Delay(50);

            // Simula Ctrl + V
            keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
            keybd_event(VK_V, 0, 0, UIntPtr.Zero);
            await Task.Delay(20);
            keybd_event(VK_V, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);

            // Se for para restaurar o clipboard original
            if (restorePreviousClipboard && previousClipboardData != null)
            {
                await Task.Delay(150);
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    try
                    {
                        Clipboard.SetDataObject(previousClipboardData);
                    }
                    catch
                    {
                        // Ignora erro ao restaurar clipboard
                    }
                });
            }
        }
    }
}
