using Newtonsoft.Json;

namespace ai_advent.GigaChatApi;

public class TokenResponse
{
    [JsonProperty("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonProperty("expires_at")]
    public long ExpiresAt { get; set; }
}