using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.Application.Services
{
    public interface IDocumentProcessor
    {
        Task<IEnumerable<(string id, string text)>> ExtractChunksAsync(Stream documentStream, string fileName);
    }
}
