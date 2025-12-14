using Docs_edits.Data;
using Docs_edits.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Docs_edits.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly AppDbContext _context;

        public DocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Document>> GetAllDocsAsync()
        {
            return await _context.Documents.ToListAsync();
        }

        public async Task<Document> AddDocAsync(Document document)
        {
            
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
            return document;
        }
    }
}
