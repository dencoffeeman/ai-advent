// День 8. Агент с памятью — подсчёт и визуализация токенов

using ai_advent.GigaChatApi;
using Newtonsoft.Json;

namespace ai_advent.Tasks;

public class TaskDay8
{
    private readonly GigaChatAgent _agent;
    private readonly string _historyPath;
    private int _requestCount;

    public TaskDay8(GigaChatAgent agent, string historyDir = ".")
    {
        _agent = agent;
        _historyPath = Path.Combine(historyDir, "chat_history_day8.json");
    }

    public async Task RunAsync()
    {
        Console.WriteLine("=== GigaChat Agent — подсчёт токенов (Day 8) ===");
        Console.WriteLine("Команды: /exit — выход, /systemprompt <текст> — сменить system prompt");
        Console.WriteLine("         /clear — очистить историю, /stats — статистика сессии");

        var restored = TryLoadHistory();
        if (restored)
            PrintRestoredHistory();

        PrintSystemPrompt();
        Console.WriteLine();

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("> ");
            Console.ResetColor();

            var input = Console.ReadLine();

            if (input is null || input.Trim().Equals("/exit", StringComparison.OrdinalIgnoreCase))
            {
                SaveHistory();
                PrintSessionStats();
                Console.WriteLine("До свидания!");
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
                continue;

            var trimmed = input.Trim();

            if (trimmed.Equals("/clear", StringComparison.OrdinalIgnoreCase))
            {
                _agent.Reset();
                _requestCount = 0;
                DeleteHistory();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("История очищена.");
                Console.ResetColor();
                PrintSystemPrompt();
                Console.WriteLine();
                continue;
            }

            if (trimmed.Equals("/stats", StringComparison.OrdinalIgnoreCase))
            {
                PrintSessionStats();
                continue;
            }

            if (trimmed.StartsWith("/systemprompt", StringComparison.OrdinalIgnoreCase))
            {
                var newPrompt = trimmed.Length > "/systemprompt".Length
                    ? trimmed["/systemprompt".Length..].Trim()
                    : null;

                _agent.SetSystemPrompt(string.IsNullOrWhiteSpace(newPrompt) ? null : newPrompt);
                _requestCount = 0;
                SaveHistory();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("System prompt обновлён. История диалога сброшена.");
                Console.ResetColor();
                PrintSystemPrompt();
                Console.WriteLine();
                continue;
            }

            try
            {
                var promptTokensBefore = _agent.TotalPromptTokens;
                var completionTokensBefore = _agent.TotalCompletionTokens;

                var response = await _agent.SendAsync(trimmed);
                _requestCount++;
                SaveHistory();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine();
                Console.WriteLine(response.Content);
                Console.ResetColor();

                PrintTokenMetrics(response, promptTokensBefore, completionTokensBefore);
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine();
            }
        }
    }

    private void PrintTokenMetrics(ChatResponse response, int promptTokensBefore, int completionTokensBefore)
    {
        var requestPrompt = response.PromptTokens;
        var requestCompletion = response.CompletionTokens;
        var requestTotal = response.TotalTokens;

        var historyPrompt = _agent.TotalPromptTokens;
        var historyCompletion = _agent.TotalCompletionTokens;
        var historyTotal = historyPrompt + historyCompletion;

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("┌─────────────────────────────────────────────────┐");
        Console.WriteLine("│              Метрики токенов                    │");
        Console.WriteLine("├─────────────────────────────────────────────────┤");
        Console.WriteLine($"│ Текущий запрос (prompt):     {requestPrompt,8} tok       │");
        Console.WriteLine($"│ Ответ модели (completion):   {requestCompletion,8} tok       │");
        Console.WriteLine($"│ Итого за запрос:             {requestTotal,8} tok       │");
        Console.WriteLine("├─────────────────────────────────────────────────┤");
        Console.WriteLine($"│ Σ prompt (вся история):      {historyPrompt,8} tok       │");
        Console.WriteLine($"│ Σ completion (вся история):  {historyCompletion,8} tok       │");
        Console.WriteLine($"│ Σ всего токенов:             {historyTotal,8} tok       │");
        Console.WriteLine("├─────────────────────────────────────────────────┤");
        Console.WriteLine($"│ Время ответа:           {response.Elapsed.TotalSeconds,8:F2} сек       │");
        Console.WriteLine($"│ Стоимость запроса:      {response.Cost,8:F4} ₽         │");
        Console.WriteLine($"│ Σ стоимость сессии:     {_agent.TotalCost,8:F4} ₽         │");
        Console.WriteLine("└─────────────────────────────────────────────────┘");
        Console.ResetColor();
    }

    private bool TryLoadHistory()
    {
        if (!File.Exists(_historyPath))
            return false;

        try
        {
            var json = File.ReadAllText(_historyPath);
            var session = JsonConvert.DeserializeObject<SessionData>(json);

            if (session?.Messages is not { Count: > 0 })
                return false;

            _agent.LoadHistory(session.Messages, session.TotalPromptTokens,
                session.TotalCompletionTokens, session.TotalCost);
            _requestCount = session.RequestCount;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void SaveHistory()
    {
        var session = new SessionData
        {
            Messages = _agent.History.ToList(),
            TotalPromptTokens = _agent.TotalPromptTokens,
            TotalCompletionTokens = _agent.TotalCompletionTokens,
            TotalCost = _agent.TotalCost,
            RequestCount = _requestCount,
            SavedAt = DateTime.UtcNow
        };

        var dir = Path.GetDirectoryName(_historyPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var json = JsonConvert.SerializeObject(session, Formatting.Indented);
        File.WriteAllText(_historyPath, json);
    }

    private void DeleteHistory()
    {
        if (File.Exists(_historyPath))
            File.Delete(_historyPath);
    }

    private void PrintRestoredHistory()
    {
        var userMessages = _agent.History.Count(m => m.Role == "user");
        var totalTokens = _agent.TotalPromptTokens + _agent.TotalCompletionTokens;

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"--- История восстановлена: {userMessages} сообщ., " +
                          $"{totalTokens} tok, стоимость: {_agent.TotalCost:F4}₽ ---");
        Console.ResetColor();
        Console.WriteLine();

        foreach (var msg in _agent.History)
        {
            switch (msg.Role)
            {
                case "system":
                    continue;
                case "user":
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($"> {msg.Content}");
                    break;
                case "assistant":
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine(msg.Content);
                    break;
            }

            Console.ResetColor();
            Console.WriteLine();
        }

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("--- Конец истории ---");
        Console.ResetColor();
    }

    private void PrintSystemPrompt()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(_agent.SystemPrompt is not null
            ? $"System prompt: {_agent.SystemPrompt}"
            : "System prompt: (не задан)");
        Console.ResetColor();
    }

    private void PrintSessionStats()
    {
        var historyTotal = _agent.TotalPromptTokens + _agent.TotalCompletionTokens;
        var avgPrompt = _requestCount > 0 ? _agent.TotalPromptTokens / (double)_requestCount : 0;
        var avgCompletion = _requestCount > 0 ? _agent.TotalCompletionTokens / (double)_requestCount : 0;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("╔═══════════════════════════════════════════════════╗");
        Console.WriteLine("║            Статистика сессии (Day 8)              ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════╣");
        Console.WriteLine($"║ Запросов:                          {_requestCount,8}        ║");
        Console.WriteLine($"║ Сообщений в истории:               {_agent.History.Count,8}        ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════╣");
        Console.WriteLine($"║ Σ токенов prompt:                  {_agent.TotalPromptTokens,8} tok    ║");
        Console.WriteLine($"║ Σ токенов completion:              {_agent.TotalCompletionTokens,8} tok    ║");
        Console.WriteLine($"║ Σ токенов всего:                   {historyTotal,8} tok    ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════╣");
        Console.WriteLine($"║ Среднее prompt / запрос:           {avgPrompt,8:F0} tok    ║");
        Console.WriteLine($"║ Среднее completion / запрос:       {avgCompletion,8:F0} tok    ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════╣");
        Console.WriteLine($"║ Общая стоимость:                   {_agent.TotalCost,8:F4} ₽      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    private class SessionData
    {
        public List<Message> Messages { get; set; } = [];
        public int TotalPromptTokens { get; set; }
        public int TotalCompletionTokens { get; set; }
        public decimal TotalCost { get; set; }
        public int RequestCount { get; set; }
        public DateTime SavedAt { get; set; }
    }
}
