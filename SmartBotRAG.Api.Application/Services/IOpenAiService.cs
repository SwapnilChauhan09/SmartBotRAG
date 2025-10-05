using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.Application.Services
{
    public interface IOpenAiService
    {
        Task<float[]> EmbedAsync(string text);
        Task<string> GenerateAnswerAsync(string prompt);
    }
}
