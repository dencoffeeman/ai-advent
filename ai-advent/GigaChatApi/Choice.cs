using Newtonsoft.Json;

namespace ai_advent.GigaChatApi;

public class Choice
{
    [JsonProperty("message")]
    public Message? Message { get; set; }
}