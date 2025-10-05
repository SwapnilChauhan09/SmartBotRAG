using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.Application.Services
{
    public class LocalBlobStorage : IDocumentStorage
    {
        private readonly string _baseFolder;
        public LocalBlobStorage(string baseFolder)
        {
            _baseFolder = baseFolder;
            Directory.CreateDirectory(_baseFolder);
        }

        public async Task<string> SaveAsync(Stream content, string filename)
        {
            var safe = Path.GetFileName(filename);
            var path = Path.Combine(_baseFolder, $"{Guid.NewGuid()}_{safe}");
            using var fs = File.Create(path);
            await content.CopyToAsync(fs);
            return path;
        }

        public Task<Stream> OpenReadAsync(string path)
        {
            Stream s = File.OpenRead(path);
            return Task.FromResult(s);
        }

        public Task<IEnumerable<string>> ListAllAsync()
        {
            var files = Directory.EnumerateFiles(_baseFolder).ToList().AsEnumerable();
            return Task.FromResult(files);
        }
    }
}
