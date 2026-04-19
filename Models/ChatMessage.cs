namespace LlmChatApp.Models;

public record ChatMessage(
    string Role,      // "user" | "assistant"
    string Content,
    DateTime Timestamp
);
