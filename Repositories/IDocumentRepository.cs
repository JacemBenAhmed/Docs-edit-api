using Docs_edits.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Docs_edits.Repositories
{
    public interface IDocumentRepository
    {
        Task<IEnumerable<Document>> GetAllDocsAsync();
        Task<Document> AddDocAsync(Document document);
    }
}
