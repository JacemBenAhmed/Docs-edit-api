using Docs_edits.DTOs;
using Docs_edits.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Docs_edits.Services
{
    public interface IDocumentService
    {
        Task<IEnumerable<Document>> GetAllDocsAsync();
        Task<Document> AddDocAsync(CreateDocumentDto documentDto);
    }
}
