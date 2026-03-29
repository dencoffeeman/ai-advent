// День 7. Агент с памятью — сохранение и загрузка истории диалога

using ai_advent.GigaChatApi;
using Newtonsoft.Json;

namespace ai_advent.Tasks;

public class TaskDay7
{
    private readonly GigaChatAgent _agent;
    private readonly string _historyPath;

    public TaskDay7(GigaChatAgent agent, string historyDir = ".")
    {
        _agent = agent;
        _historyPath = Path.Combine(historyDir, "chat_history.json");
    }

    public async Task RunAsync()
    {
        Console.WriteLine("=== GigaChat Agent с памятью (Day 7) ===");
        Console.WriteLine("Команды: /exit — выход, /systemprompt <текст> — сменить system prompt, /clear — очистить историю");

        var restored = TryLoadHistory();
        if (restored)
        {
            PrintRestoredHistory();
        }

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
                DeleteHistory();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("История очищена.");
                Console.ResetColor();
                PrintSystemPrompt();
                Console.WriteLine();
                continue;
            }

            if (trimmed.StartsWith("/systemprompt", StringComparison.OrdinalIgnoreCase))
            {
                var newPrompt = trimmed.Length > "/systemprompt".Length
                    ? trimmed["/systemprompt".Length..].Trim()
                    : null;

                _agent.SetSystemPrompt(string.IsNullOrWhiteSpace(newPrompt) ? null : newPrompt);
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
                var response = await _agent.SendAsync(trimmed);
                SaveHistory();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine();
                Console.WriteLine(response.Content);
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"[токены: {response.TotalTokens} | время: {response.Elapsed.TotalSeconds:F1}с | стоимость: {response.Cost:F4}₽]");
                Console.ResetColor();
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
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"--- История восстановлена: {userMessages} сообщ., стоимость: {_agent.TotalCost:F4}₽ ---");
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
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- Статистика сессии ---");
        Console.WriteLine($"Сообщений: {_agent.History.Count(m => m.Role == "user")}");
        Console.WriteLine($"Всего токенов промпта: {_agent.TotalPromptTokens}");
        Console.WriteLine($"Всего токенов ответа: {_agent.TotalCompletionTokens}");
        Console.WriteLine($"Общая стоимость: {_agent.TotalCost:F4}₽");
        Console.ResetColor();
        Console.WriteLine();
    }

    private class SessionData
    {
        public List<Message> Messages { get; set; } = [];
        public int TotalPromptTokens { get; set; }
        public int TotalCompletionTokens { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime SavedAt { get; set; }
    }
}
