using System;
using System.Windows;
using System.Windows.Media;

namespace ParrotWin.UI
{
    public partial class FloatingOverlayWindow : Window
    {
        public FloatingOverlayWindow()
        {
            InitializeComponent();
            PositionAtBottomCenter();
        }

        public void PositionAtBottomCenter()
        {
            var workArea = SystemParameters.WorkArea;
            Left = workArea.Left + (workArea.Width - Width) / 2;
            Top = workArea.Bottom - Height - 40; // 40px acima da barra de tarefas
        }

        public void SetRecordingState()
        {
            Dispatcher.Invoke(() =>
            {
                StatusText.Text = "Ouvindo...";
                StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444")); // Red
                AudioLevelBar.Visibility = Visibility.Visible;
            });
        }

        public void SetTranscribingState()
        {
            Dispatcher.Invoke(() =>
            {
                StatusText.Text = "Transcrevendo...";
                StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B82F6")); // Blue
                AudioLevelBar.Value = 0;
            });
        }

        public void UpdateAudioLevel(float level)
        {
            Dispatcher.Invoke(() =>
            {
                AudioLevelBar.Value = Math.Min(1.0, level * 3); // Amplifica a resposta visual do mic
            });
        }
    }
}
