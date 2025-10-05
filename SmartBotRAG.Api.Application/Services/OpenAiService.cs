using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.Application.Services
{
    public class OpenAiService : IOpenAiService
    {
        private readonly string? _apiKey;
        private readonly HttpClient _http;
        public OpenAiService()
        {
            _apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            _http = new HttpClient();
            if (!string.IsNullOrEmpty(_apiKey))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            }
        }

        public async Task<float[]> EmbedAsync(string text)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                var rnd = new Random(text.GetHashCode());
                return Enumerable.Range(0, 1536).Select(_ => (float)rnd.NextDouble()).ToArray();
            }

            var req = new
            {
                input = text,
                model = "text-embedding-3-small"
            };
            var r = await _http.PostAsync("https://api.openai.com/v1/embeddings", new StringContent(JsonSerializer.Serialize(req), System.Text.Encoding.UTF8, "application/json"));
            r.EnsureSuccessStatusCode();
            var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
            var arr = doc.RootElement.GetProperty("data")[0].GetProperty("embedding");
            var list = arr.EnumerateArray().Select(x => x.GetSingle()).ToArray();
            return list;
        }

        public async Task<string> GenerateAnswerAsync(string prompt)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return prompt.Length > 800 ? prompt.Substring(0, 800) + "..." : prompt;
            }

            var req = new
            {
                model = "gpt-4o-mini",
                input = prompt
            };
            var r = await _http.PostAsync("https://api.openai.com/v1/responses", new StringContent(JsonSerializer.Serialize(req), System.Text.Encoding.UTF8, "application/json"));
            r.EnsureSuccessStatusCode();
            var text = await r.Content.ReadAsStringAsync();
            return text;
        }
    }
}
