// 🔥 День 2. Формат ответа
//
// Отправьте один и тот же запрос, но:
// 👉 добавьте явное описание формата ответа
// 👉 добавьте ограничение на длину ответа
// 👉 добавьте условие завершения ответа (stop sequence или явную инструкцию)
//
// Сравните ответы:
// 👉 без ограничений
// 👉 с ограничениями
//
// Результат:
// Один и тот же запрос с разным уровнем контроля ответа через API
//
// Формат:
// Видео + Код

using ai_advent.GigaChatApi;

namespace ai_advent.Tasks;

public class TaskDay2
{
    private readonly GigaChatClient _client;
    private readonly string _reportsDir;

    private const string BasicPrompt = @"Какие самые известные игры жанра RPG?";
    private const string SystemPrompt = @"Ответ дай как геймер с огромным игровым опытом";
    
    public TaskDay2(GigaChatClient client, string reportsDir)
    {
        _client = client;
        _reportsDir = reportsDir;
    }

    public async Task RunAsync()
    {
        var results = new List<ChatResponse>();
        var reportPath = Path.Combine(_reportsDir, $"report_day_2_{DateTime.Now:yyyyMMdd_HHmmss}.md");

        try
        {
            results.Add(await RequestBasic());
            results.Add(await RequestSpecificFormat());
            results.Add(await RequestSpecificFormatMaxTokens());
            results.Add(await RequestSpecificFormatExitAfterTop3());
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Ошибка: {ex.Message}");
        }

        ReportPrinter.SaveReport(results, reportPath, includeSummaryTable: false);
    }

    private async Task<ChatResponse> RequestBasic()
    {
        Console.WriteLine("Ответ без ограничений");

        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = BasicPrompt
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }

    private async Task<ChatResponse> RequestSpecificFormat()
    {
        Console.WriteLine("Ответ с явным описанием формата ответа");

        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = BasicPrompt,
            SystemPrompt = SystemPrompt
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }

    private async Task<ChatResponse> RequestSpecificFormatMaxTokens()
    {
        Console.WriteLine("Ответ с ограничением по длине ответа");

        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = BasicPrompt,
            SystemPrompt = SystemPrompt,
            MaxTokens = 50
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }

    private async Task<ChatResponse> RequestSpecificFormatExitAfterTop3()
    {
        Console.WriteLine("Ответ с явным условием завершения");

        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = $"{BasicPrompt} Остановись как только перечислишь TOP 3 игр данного жанра",
            SystemPrompt = SystemPrompt
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }
}
