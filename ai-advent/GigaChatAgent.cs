using ai_advent.GigaChatApi;

namespace ai_advent;

public class GigaChatAgent
{
    private readonly GigaChatClient _client;
    private readonly List<Message> _history = [];
    private readonly string _model;

    public string? SystemPrompt { get; private set; }
    public IReadOnlyList<Message> History => _history;
    public int TotalPromptTokens { get; private set; }
    public int TotalCompletionTokens { get; private set; }
    public decimal TotalCost { get; private set; }

    public GigaChatAgent(GigaChatClient client, string model = "GigaChat", string? systemPrompt = null)
    {
        _client = client;
        _model = model;
        SystemPrompt = systemPrompt;

        if (!string.IsNullOrWhiteSpace(systemPrompt))
            _history.Add(new Message { Role = "system", Content = systemPrompt });
    }

    public void SetSystemPrompt(string? newPrompt)
    {
        SystemPrompt = newPrompt;

        _history.Clear();
        TotalPromptTokens = 0;
        TotalCompletionTokens = 0;
        TotalCost = 0m;

        if (!string.IsNullOrWhiteSpace(newPrompt))
            _history.Add(new Message { Role = "system", Content = newPrompt });
    }

    public async Task<ChatResponse> SendAsync(string userMessage)
    {
        _history.Add(new Message { Role = "user", Content = userMessage });

        var response = await _client.ChatAsync(_history, _model);

        var assistantContent = response.Content;
        _history.Add(new Message { Role = "assistant", Content = assistantContent });

        TotalPromptTokens += response.PromptTokens;
        TotalCompletionTokens += response.CompletionTokens;
        TotalCost += response.Cost;

        return response;
    }

    public void LoadHistory(IEnumerable<Message> messages, int totalPromptTokens = 0,
        int totalCompletionTokens = 0, decimal totalCost = 0m)
    {
        _history.Clear();
        _history.AddRange(messages);
        TotalPromptTokens = totalPromptTokens;
        TotalCompletionTokens = totalCompletionTokens;
        TotalCost = totalCost;

        var systemMsg = _history.FirstOrDefault(m => m.Role == "system");
        SystemPrompt = systemMsg?.Content;
    }

    public void Reset()
    {
        _history.Clear();
        TotalPromptTokens = 0;
        TotalCompletionTokens = 0;
        TotalCost = 0m;

        if (!string.IsNullOrWhiteSpace(SystemPrompt))
            _history.Add(new Message { Role = "system", Content = SystemPrompt });
    }
}
