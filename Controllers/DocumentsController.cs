using Docs_edits.DTOs;
using Docs_edits.Models;
using Docs_edits.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Docs_edits.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _service;

        public DocumentController(IDocumentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Document>>> GetAllDocs()
        {
            var docs = await _service.GetAllDocsAsync();
            return Ok(docs);
        }

        [HttpPost]
        public async Task<ActionResult<Document>> AddDoc([FromBody] CreateDocumentDto documentDto)
        {
            if (documentDto == null) return BadRequest("Document cannot be null.");

            var addedDoc = await _service.AddDocAsync(documentDto);
            return CreatedAtAction(nameof(GetAllDocs), new { id = addedDoc.Id }, addedDoc);
        }
    }
}
