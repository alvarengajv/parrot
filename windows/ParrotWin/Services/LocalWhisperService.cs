using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Whisper.net;

namespace ParrotWin.Services
{
    public class LocalWhisperService
    {
        private readonly string _modelsDir;
        private WhisperFactory? _whisperFactory;
        private string? _currentLoadedModelPath;
        private static readonly HttpClient HttpClient = new HttpClient();

        public LocalWhisperService()
        {
            _modelsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ParrotWin", "models");
            Directory.CreateDirectory(_modelsDir);
        }

        public async Task<string> TranscribeAsync(byte[] wavAudioBytes, string modelName = "ggml-base.bin", string language = "pt")
        {
            var modelPath = Path.Combine(_modelsDir, modelName);
            if (!File.Exists(modelPath))
            {
                await DownloadModelAsync(modelName, modelPath);
            }

            if (_whisperFactory == null || _currentLoadedModelPath != modelPath)
            {
                _whisperFactory?.Dispose();
                _whisperFactory = WhisperFactory.FromPath(modelPath);
                _currentLoadedModelPath = modelPath;
            }

            var builder = _whisperFactory.CreateBuilder();

            if (!string.IsNullOrWhiteSpace(language) && language != "auto")
            {
                builder.WithLanguage(language);
            }

            using var processor = builder.Build();
            using var audioStream = new MemoryStream(wavAudioBytes);

            var sb = new StringBuilder();
            await foreach (var segment in processor.ProcessAsync(audioStream))
            {
                sb.Append(segment.Text);
            }

            return sb.ToString().Trim();
        }

        private async Task DownloadModelAsync(string modelName, string targetPath)
        {
            string url = $"https://huggingface.co/ggerganov/whisper.cpp/resolve/main/{modelName}";
            
            var response = await HttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            using var streamToReadFrom = await response.Content.ReadAsStreamAsync();
            using var streamToWriteTo = File.Open(targetPath, FileMode.Create);
            await streamToReadFrom.CopyToAsync(streamToWriteTo);
        }
    }
}
