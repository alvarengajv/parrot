using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace ParrotWin.Services
{
    public class CloudWhisperService
    {
        private static readonly HttpClient HttpClient = new HttpClient();

        public async Task<string> TranscribeAsync(byte[] wavAudioBytes, string apiKey, string model = "whisper-1", string language = "pt")
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("Chave de API do OpenAI não informada.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/audio/transcriptions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            using var content = new MultipartFormDataContent();
            var audioContent = new ByteArrayContent(wavAudioBytes);
            audioContent.Headers.ContentType = MediaTypeHeaderValue.Parse("audio/wav");

            content.Add(audioContent, "file", "audio.wav");
            content.Add(new StringContent(model), "model");
            if (!string.IsNullOrWhiteSpace(language) && language != "auto")
            {
                content.Add(new StringContent(language), "language");
            }

            request.Content = content;

            var response = await HttpClient.SendAsync(request);
            var jsonResult = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Erro da API OpenAI: {response.StatusCode} - {jsonResult}");
            }

            using var doc = JsonDocument.Parse(jsonResult);
            if (doc.RootElement.TryGetProperty("text", out var textProp))
            {
                return textProp.GetString()?.Trim() ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
