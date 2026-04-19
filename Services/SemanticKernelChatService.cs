using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using System.Runtime.CompilerServices;

namespace LlmChatApp.Services;

public class SemanticKernelChatService : IChatService
{
    private readonly IChatCompletionService _chat;
    private readonly ChatHistory _history = new();

    public SemanticKernelChatService(string apiKey, string model = "gemini-3.1-flash-lite-preview")
    {
        var builder = Kernel.CreateBuilder();

        // 모델 이름 접두사로 Google Gemini인지 OpenAI GPT인지 구분하여 적절한 커넥터를 추가
        if (model.StartsWith("gemini", StringComparison.OrdinalIgnoreCase))
        {
            builder.AddGoogleAIGeminiChatCompletion(
                modelId: model,
                apiKey: apiKey
            );
        }
        else if (model.StartsWith("gpt", StringComparison.OrdinalIgnoreCase))
        {
            builder.AddOpenAIChatCompletion(
                model, 
                apiKey
            );
        }

        var kernel = builder.Build();
        _chat = kernel.GetRequiredService<IChatCompletionService>();
        _history.AddSystemMessage(
            "You are a helpful assistant. Answer concisely and clearly.");
    }

    public async IAsyncEnumerable<string> SendAsync(
        string userMessage,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        _history.AddUserMessage(userMessage);

        var sb = new System.Text.StringBuilder();

        await foreach (var chunk in _chat.GetStreamingChatMessageContentsAsync(
            _history, cancellationToken: ct))
        {
            var token = chunk.Content ?? "";
            sb.Append(token);
            yield return token;
        }

        // 완성된 응답을 히스토리에 추가
        _history.AddAssistantMessage(sb.ToString());
    }
}
