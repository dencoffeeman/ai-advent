using Newtonsoft.Json;

namespace ai_advent.GigaChatApi;

public class ChatResponse
{
    [JsonProperty("choices")]
    public List<Choice>? Choices { get; set; }

    [JsonProperty("usage")]
    public UsageTokens? Usage { get; set; }

    [JsonIgnore] public string Model { get; set; } = string.Empty;
    [JsonIgnore] public string Prompt { get; set; } = string.Empty;
    [JsonIgnore] public double? Temperature { get; set; }
    [JsonIgnore] public TimeSpan Elapsed { get; set; }
    [JsonIgnore] public decimal Cost { get; set; }

    [JsonIgnore]
    public string Content =>
        Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;

    [JsonIgnore] public int PromptTokens => Usage?.PromptTokens ?? 0;
    [JsonIgnore] public int CompletionTokens => Usage?.CompletionTokens ?? 0;
    [JsonIgnore] public int TotalTokens => Usage?.TotalTokens ?? 0;
}
