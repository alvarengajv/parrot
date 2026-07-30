using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using ParrotWin.Models;

namespace ParrotWin.Services
{
    public class HistoryService
    {
        private readonly string _filePath;
        public ObservableCollection<DictationHistoryItem> Items { get; private set; } = new();

        public HistoryService()
        {
            var appDataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ParrotWin");
            Directory.CreateDirectory(appDataDir);
            _filePath = Path.Combine(appDataDir, "history.json");
            Load();
        }

        public void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    var loaded = JsonSerializer.Deserialize<List<DictationHistoryItem>>(json);
                    if (loaded != null)
                    {
                        Items.Clear();
                        foreach (var item in loaded.OrderByDescending(x => x.Timestamp))
                        {
                            Items.Add(item);
                        }
                    }
                }
            }
            catch
            {
                // Ignora falha de leitura do histórico
            }
        }

        public void AddItem(string text, string provider)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            var newItem = new DictationHistoryItem
            {
                Text = text.Trim(),
                Provider = provider,
                Timestamp = DateTime.Now
            };

            Items.Insert(0, newItem);

            // Manter no máximo 100 itens no histórico
            while (Items.Count > 100)
            {
                Items.RemoveAt(Items.Count - 1);
            }

            Save();
        }

        public void Clear()
        {
            Items.Clear();
            Save();
        }

        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(Items.ToList(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar histórico: {ex.Message}");
            }
        }
    }
}
