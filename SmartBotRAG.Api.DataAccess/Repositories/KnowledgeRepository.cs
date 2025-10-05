using SmartBotRAG.Api.Contracts.Models;
using SmartBotRAG.Api.DataAccess.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SmartBotRAG.Api.DataAccess.Repositories
{
    public class KnowledgeRepository : IKnowledgeRepository
    {
        private readonly ApplicationDbContext _db;
        public KnowledgeRepository(ApplicationDbContext db) { _db = db; }

        public async Task<KnowledgeItem?> FindByKeyAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;
            return await _db.KnowledgeItems.FirstOrDefaultAsync(k => k.Key == key);
        }

        public async Task<IEnumerable<KnowledgeItem>> SearchByRoleAsync(string role, string query)
        {
            return await _db.KnowledgeItems
                .Where(k => (k.Role == role || k.Role.ToLower() == "admin") && (k.Title.Contains(query) || k.Content.Contains(query)))
                .ToListAsync();
        }

        public async Task AddDocumentRecordAsync(DocumentRecord record)
        {
            _db.DocumentRecords.Add(record);
            await _db.SaveChangesAsync();
        }
    }
}
