// День 6. Первый агент

namespace ai_advent.Tasks;

public class TaskDay6
{
    private readonly GigaChatAgent _agent;

    public TaskDay6(GigaChatAgent agent)
    {
        _agent = agent;
    }

    public async Task RunAsync()
    {
        Console.WriteLine("=== GigaChat Agent ===");
        Console.WriteLine("Команды: /exit — выход, /systemprompt <текст> — сменить system prompt");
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
                PrintSessionStats();
                Console.WriteLine("До свидания!");
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
                continue;

            var trimmed = input.Trim();

            if (trimmed.StartsWith("/systemprompt", StringComparison.OrdinalIgnoreCase))
            {
                var newPrompt = trimmed.Length > "/systemprompt".Length
                    ? trimmed["/systemprompt".Length..].Trim()
                    : null;

                _agent.SetSystemPrompt(string.IsNullOrWhiteSpace(newPrompt) ? null : newPrompt);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("System prompt обновлён. История диалога сброшена.");
                Console.ResetColor();
                PrintSystemPrompt();
                Console.WriteLine();
                continue;
            }

            try
            {
                var response = await _agent.SendAsync(input);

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
}
