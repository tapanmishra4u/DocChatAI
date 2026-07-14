using Microsoft.KernelMemory;

namespace DocChat.API.Services;

public class DocumentMemoryService
{
    private readonly IKernelMemory _memory;

    public DocumentMemoryService(IConfiguration config)
    {
        // In a real enterprise app, you'd use Azure OpenAI + Azure AI Search / Qdrant
        _memory = new KernelMemoryBuilder()
            .WithOpenAI(new OpenAIConfig { APIKey = config["OpenAI:ApiKey"] ?? "fake-key" })
            .Build<MemoryServerless>();
    }

    public async Task IngestDocumentAsync(Stream fileStream, string fileName, string documentId)
    {
        await _memory.ImportDocumentAsync(fileStream, fileName, documentId);
    }

    public async Task<string> AskAsync(string question)
    {
        var answer = await _memory.AskAsync(question);
        return answer.Result;
    }
}
