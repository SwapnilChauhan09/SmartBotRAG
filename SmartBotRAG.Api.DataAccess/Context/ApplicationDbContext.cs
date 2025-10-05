using Microsoft.EntityFrameworkCore;
using SmartBotRAG.Api.Contracts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBotRAG.Api.DataAccess.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts) : base(opts) { }

        public DbSet<KnowledgeItem> KnowledgeItems { get; set; }
        public DbSet<DocumentRecord> DocumentRecords { get; set; }
    }
}
