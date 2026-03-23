// 🔥День 4. Температура
//
// Выполните один и тот же запрос с параметрами:
// 👉 temperature = 0
// 👉 temperature = 0.7
// 👉 temperature = 1.2
//
// Сравните ответы по:
// 👉 точности
// 👉 креативности
// 👉 разнообразию
//
// Сформулируйте:
// 👉 для каких задач лучше подходит каждая настройка
//
// Результат:
// Примеры ответов с разной температурой и выводы по их использованию
//
// Формат:
// Видео + Код

using ai_advent.GigaChatApi;

namespace ai_advent.Tasks;

public class TaskDay4
{
    private readonly GigaChatClient _client;
    private readonly string _reportsDir;

    public TaskDay4(GigaChatClient client, string reportsDir)
    {
        _client = client;
        _reportsDir = reportsDir;
    }

    public async Task RunAsync()
    {
        string prompt = "Придумай инопланетный артефакт для игры в жанре RPG в сеттинге сай фай. Ответ должен содержать название и описание артефакта.";
        double?[] temperatures = [null, 0, 0.7, 1.2, 1.95];

        var results = new List<ChatResponse>();
        var reportPath = Path.Combine(_reportsDir, $"report_day_4_{DateTime.Now:yyyyMMdd_HHmmss}.md");

        try
        {
            foreach (var temp in temperatures)
            {
                var chatPrompt = new ChatPrompt { Prompt = prompt, Temperature = temp };
                var response = await _client.AskFullAsync(chatPrompt);
                ReportPrinter.PrintSingle(response);
                results.Add(response);
            }
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Ошибка: {ex.Message}");
        }

        ReportPrinter.PrintSummaryTable(results);
        ReportPrinter.SaveReport(results, reportPath);
    }
}
