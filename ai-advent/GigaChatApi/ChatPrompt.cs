namespace ai_advent.GigaChatApi;

public class ChatPrompt
{
    public required string Prompt { get; init; }
    public string? SystemPrompt { get; init; }
    public string Model { get; init; } = "GigaChat";
    public double? Temperature { get; init; }
    public int? MaxTokens { get; init; }
}
