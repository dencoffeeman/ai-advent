// 🔥День 5. Версии моделей
//
// Выполните один и тот же запрос:
// 👉 на слабой модели
// 👉 на средней модели
// 👉 на сильной модели
//
// (например: из начала, середины и конца списка HuggingFace)
//
// Замерьте:
// 👉 время ответа
// 👉 количество токенов
// 👉 стоимость (если модель платная)
//
// Сравните:
// 👉 качество ответов
// 👉 скорость
// 👉 ресурсоёмкость
//
// Результат:
// Короткий вывод о различиях между моделями + ссылки
//
// Формат:
// Видео + Код

using ai_advent.GigaChatApi;

namespace ai_advent.Tasks;

public class TaskDay5
{
    private readonly GigaChatClient _client;
    private readonly string _reportsDir;

    public TaskDay5(GigaChatClient client, string reportsDir)
    {
        _client = client;
        _reportsDir = reportsDir;
    }

    public async Task RunAsync()
    {
        string prompt = "Придумай легенду для персонажа игры в жанре RPG в сеттинге сай фай";
        string[] models = ["GigaChat", "GigaChat-Pro", "GigaChat-Max"];

        var results = new List<ChatResponse>();
        var reportPath = Path.Combine(_reportsDir, $"report_day_5_{DateTime.Now:yyyyMMdd_HHmmss}.md");

        try
        {
            foreach (var model in models)
            {
                var chatPrompt = new ChatPrompt { Prompt = prompt, Model = model };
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
