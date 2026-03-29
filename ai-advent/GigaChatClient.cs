using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using ai_advent.GigaChatApi;
using Newtonsoft.Json;

namespace ai_advent;

public class GigaChatClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly string _authKey;
    private readonly string _scope;
    private string? _accessToken;
    private long _tokenExpiresAt;

    private static readonly Dictionary<string, (decimal Input, decimal Output)> Pricing = new()
    {
        ["GigaChat"]     = (0.0m, 0.0m),
        ["GigaChat-Pro"] = (3.5m, 3.5m),
        ["GigaChat-Max"] = (7.0m, 7.0m),
    };

    private const string OAuthUrl = "https://ngw.devices.sberbank.ru:9443/api/v2/oauth";
    private const string ApiBaseUrl = "https://gigachat.devices.sberbank.ru/api/v1";

    public GigaChatClient(string authKey, string scope = "GIGACHAT_API_PERS")
    {
        _authKey = authKey;
        _scope = scope;

        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };
        _httpClient = new HttpClient(handler);
    }

    public async Task<ChatResponse> AskFullAsync(ChatPrompt chatPrompt)
    {
        var messages = new List<Message>();

        if (!string.IsNullOrWhiteSpace(chatPrompt.SystemPrompt))
            messages.Add(new Message { Role = "system", Content = chatPrompt.SystemPrompt });

        messages.Add(new Message { Role = "user", Content = chatPrompt.Prompt });

        return await SendChatAsync(messages, chatPrompt.Model, chatPrompt.Temperature, chatPrompt.MaxTokens, chatPrompt.Prompt);
    }

    public async Task<ChatResponse> ChatAsync(List<Message> messages, string model = "GigaChat",
        double? temperature = null, int? maxTokens = null)
    {
        var prompt = messages.LastOrDefault(m => m.Role == "user")?.Content ?? string.Empty;
        return await SendChatAsync(messages, model, temperature, maxTokens, prompt);
    }

    private async Task<ChatResponse> SendChatAsync(List<Message> messages, string model,
        double? temperature, int? maxTokens, string prompt)
    {
        await EnsureAccessTokenAsync();

        var request = new ChatRequest
        {
            Model = model,
            Messages = messages,
        };

        if (temperature.HasValue)
            request.Temperature = temperature.Value;

        if (maxTokens.HasValue)
            request.MaxTokens = maxTokens.Value;

        var json = JsonConvert.SerializeObject(request);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}/chat/completions")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var sw = Stopwatch.StartNew();
        var response = await _httpClient.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync();
        sw.Stop();

        var chatResponse = JsonConvert.DeserializeObject<ChatResponse>(responseJson)
            ?? new ChatResponse();

        chatResponse.Elapsed = sw.Elapsed;
        chatResponse.Model = model;
        chatResponse.Prompt = prompt;
        chatResponse.Temperature = temperature;

        var (inputRate, outputRate) = Pricing.GetValueOrDefault(model, (0m, 0m));
        chatResponse.Cost = (chatResponse.PromptTokens / 1000m * inputRate)
                          + (chatResponse.CompletionTokens / 1000m * outputRate);

        return chatResponse;
    }

    private async Task EnsureAccessTokenAsync()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (_accessToken != null && now < _tokenExpiresAt - 60_000)
            return;

        using var request = new HttpRequestMessage(HttpMethod.Post, OAuthUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _authKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add("RqUID", Guid.NewGuid().ToString());
        request.Content = new FormUrlEncodedContent([new KeyValuePair<string, string>("scope", _scope)]);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseJson);
        _accessToken = tokenResponse?.AccessToken
            ?? throw new InvalidOperationException("Не удалось получить токен доступа GigaChat");
        _tokenExpiresAt = tokenResponse.ExpiresAt;
    }

    public void Dispose() => _httpClient.Dispose();
}