using DocChat.API.Services;

using Microsoft.AspNetCore.Mvc;

namespace DocChat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocChatController : ControllerBase
{
    private readonly DocumentMemoryService _memoryService;

    public DocChatController(DocumentMemoryService memoryService)
    {
        _memoryService = memoryService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadDocument(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

        using var stream = file.OpenReadStream();
        await _memoryService.IngestDocumentAsync(stream, file.FileName, Guid.NewGuid().ToString());

        return Ok(new { message = $"Document {file.FileName} ingested successfully." });
    }

    [HttpGet("ask")]
    public async Task<IActionResult> Ask(string question)
    {
        var answer = await _memoryService.AskAsync(question);
        return Ok(new { answer });
    }
}
