using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.Application.Services
{
    public interface IDocumentStorage
    {
        Task<string> SaveAsync(Stream content, string filename);
        Task<Stream> OpenReadAsync(string path);
        Task<IEnumerable<string>> ListAllAsync();
    }
}
