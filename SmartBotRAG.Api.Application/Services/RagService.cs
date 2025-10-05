using SmartBotRAG.Api.Contracts.Models;
using SmartBotRAG.Api.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.Application.Services
{
    public class RagService
    {
        private readonly IKnowledgeRepository _repo;
        private readonly IDocumentStorage _storage;
        private readonly IDocumentProcessor _processor;
        private readonly IOpenAiService _openAi;

        private readonly Dictionary<string, (float[] embedding, string text)> _vectorStore = new();

        public RagService(IKnowledgeRepository repo, IDocumentStorage storage, IDocumentProcessor processor, IOpenAiService openAi)
        {
            _repo = repo; _storage = storage; _processor = processor; _openAi = openAi;
        }

        public async Task<string> AskAsync(string question, string role)
        {
            var keyGuess = NormalizeKeyGuess(question);
            var structured = await _repo.FindByKeyAsync(keyGuess);
            if (structured != null && (structured.Role == role || structured.Role.ToLower() == "admin" ))
            {
                return structured.Content;
            }

            if (!_vectorStore.Any()) await IndexAllAsync();

            var qEmb = await _openAi.EmbedAsync(question);

            var best = _vectorStore.Select(kv => new {
                Id = kv.Key,
                Text = kv.Value.text,
                Score = CosineSimilarity(qEmb, kv.Value.embedding)
            }).OrderByDescending(x => x.Score).Take(3).ToList();

            var context = string.Join("\n---\n", best.Select(b => b.Text));

            var prompt = $"Use the following context to answer the question. Context:\n{context}\n\nQuestion: {question}\nAnswer:";
            var answer = await _openAi.GenerateAnswerAsync(prompt);
            return answer;
        }

        private double CosineSimilarity(float[] a, float[] b)
        {
            double dot = 0; double na = 0; double nb = 0;
            for (int i = 0; i < a.Length; i++) { dot += a[i] * b[i]; na += a[i] * a[i]; nb += b[i] * b[i]; }
            return dot / (Math.Sqrt(na) * Math.Sqrt(nb) + 1e-8);
        }

        private string NormalizeKeyGuess(string question)
        {
            var q = question.ToLower();
            if (q.Contains("leave")) return "leave_policy";
            if (q.Contains("password") || q.Contains("reset")) return "it_reset_pw";
            return string.Empty;
        }

        public async Task IndexAllAsync()
        {
            _vectorStore.Clear();
            foreach (var path in await _storage.ListAllAsync())
            {
                await using var s = await _storage.OpenReadAsync(path);
                var chunks = await _processor.ExtractChunksAsync(s, Path.GetFileName(path));
                foreach (var (id, text) in chunks)
                {
                    var emb = await _openAi.EmbedAsync(text);
                    _vectorStore[id] = (emb, text);
                }
            }
        }

        public async Task<string> UploadAndIndexAsync(Stream fileStream, string fileName)
        {
            var saved = await _storage.SaveAsync(fileStream, fileName);
            await _repo.AddDocumentRecordAsync(new DocumentRecord { FileName = fileName, BlobPath = saved });

            await using var s = await _storage.OpenReadAsync(saved);
            var chunks = await _processor.ExtractChunksAsync(s, fileName);
            foreach (var (id, text) in chunks)
            {
                var emb = await _openAi.EmbedAsync(text);
                _vectorStore[id] = (emb, text);
            }

            return saved;
        }
    }
}
