using Docs_edits.DTOs;
using Docs_edits.Models;
using Docs_edits.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Docs_edits.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _repository;

        public DocumentService(IDocumentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Document>> GetAllDocsAsync()
        {
            return await _repository.GetAllDocsAsync();
        }

        public async Task<Document> AddDocAsync(CreateDocumentDto documentDto)
        {
            var document = new Document
            {
                Title = documentDto.Title,
                Content = documentDto.Content,
                Description = documentDto.Description,
                Author = documentDto.Author,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            return await _repository.AddDocAsync(document);
        }
    }
}
