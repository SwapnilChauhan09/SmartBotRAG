using SmartBotRAG.Api.Contracts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.DataAccess.Repositories
{
    public interface IKnowledgeRepository
    {
        Task<KnowledgeItem?> FindByKeyAsync(string key);
        Task<IEnumerable<KnowledgeItem>> SearchByRoleAsync(string role, string query);
        Task AddDocumentRecordAsync(DocumentRecord record);
    }
}
