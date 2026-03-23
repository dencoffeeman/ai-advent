using Newtonsoft.Json;

namespace ai_advent.GigaChatApi;

public class ChatRequest
{
    [JsonProperty("model")]
    public string Model { get; set; } = "GigaChat";

    [JsonProperty("messages")]
    public List<Message> Messages { get; set; } = [];

    [JsonProperty("stream")]
    public bool Stream { get; set; } = false;

    [JsonProperty("max_tokens", NullValueHandling = NullValueHandling.Ignore)]
    public int? MaxTokens { get; set; }

    [JsonProperty("temperature", NullValueHandling = NullValueHandling.Ignore)]
    public double? Temperature { get; set; }
}