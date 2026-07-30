using System;

namespace ParrotWin.Models
{
    public class DictationHistoryItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Text { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;

        public string FormattedTime => Timestamp.ToString("HH:mm:ss - dd/MM");
    }
}
