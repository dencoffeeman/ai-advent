// 🔥 День 1. Первый запрос к LLM через API
//
// СНАЧАЛА ПОСМОТРИТЕ ВИДЕО
//
// Напишите минимальный код, который:
// 👉 отправляет запрос в LLM через API
// 👉 получает ответ
// 👉 выводит его в консоль или простой интерфейс (CLI / Web)
//
// Результат:
// Код, который отправляет запрос в LLM через API и получает ответ
//
// Формат:
// Видео + Код

using ai_advent.GigaChatApi;

namespace ai_advent.Tasks;

public class TaskDay1
{
    private const string BasicPrompt = @"Перечисли DI фреймворки для движка Unity";
    
    private readonly GigaChatClient _client;
    private readonly string _reportsDir;

    public TaskDay1(GigaChatClient client, string reportsDir)
    {
        _client = client;
        _reportsDir = reportsDir;
    }

    public async Task RunAsync()
    {
        var results = new List<ChatResponse>();
        var reportPath = Path.Combine(_reportsDir, $"report_day_1_{DateTime.Now:yyyyMMdd_HHmmss}.md");

        try
        {
            results.Add(await RequestBasic());
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Ошибка: {ex.Message}");
        }

        ReportPrinter.SaveReport(results, reportPath, includeSummaryTable: false);
    }

    private async Task<ChatResponse> RequestBasic()
    {
        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = BasicPrompt
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }
}
