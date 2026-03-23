// 🔥 День 3. Разные способы рассуждения
//
// Возьмите одну задачу
// (логическую, алгоритмическую или аналитическую)
//
// Решите её через API четырьмя способами:
// 👉 получите прямой ответ без дополнительных инструкций
// 👉 добавьте в промпт инструкцию: «решай пошагово»
// 👉 попросите модель сначала составить промпт для решения задачи,
// а затем используйте его
// 👉 создайте в промпте группу экспертов
// (например: аналитик, инженер, критик)
// и получите решение от каждого
//
// Сравните:
// 👉 отличаются ли ответы
// 👉 какой способ дал наиболее точный результат
//
// Результат:
// Несколько решений одной задачи и их сравнение
//
// Формат:
// Видео + Код

using ai_advent.GigaChatApi;

namespace ai_advent.Tasks;

public class TaskDay3
{
    private readonly GigaChatClient _client;
    private readonly string _reportsDir;

    private const string Prompt = @"
    Ты разрабатываешь AI для моба в 2D RPG.
    У моба есть 3 игрока в зоне:
    Игрок A (дистанция: 5, нанесённый урон: 100)
    Игрок B (дистанция: 3, нанесённый урон: 40)
    Игрок C (дистанция: 8, нанесённый урон: 120)
    Игрок D (дистанция: 20, нанесённый урон: 300)

    Нанесённый урон - это суммарный урон, который игрок уже нанёс мобу за текущий бой
    Правила агро:
    1) Если игрок дальше чем 10 единиц — он игнорируется
    2) Базовый агро рассчитывается по формуле:   агро = урон + (1 / дистанция) * 50

    Приоритет правил сверху вниз.
    Вопрос: кого моб выберет в качестве цели и почему?";

    public TaskDay3(GigaChatClient client, string reportsDir)
    {
        _client = client;
        _reportsDir = reportsDir;
    }

    public async Task RunAsync()
    {
        var results = new List<ChatResponse>();
        var reportPath = Path.Combine(_reportsDir, $"report_day_3_{DateTime.Now:yyyyMMdd_HHmmss}.md");

        try
        {
            results.Add(await RequestBasic());
            results.Add(await RequestStepByStep());
            results.AddRange(await RequestModelGeneratedPrompt());
            results.AddRange(await RequestExpertGroup());
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Ошибка: {ex.Message}");
        }

        ReportPrinter.SaveReport(results, reportPath, includeSummaryTable: false);
    }

    private async Task<ChatResponse> RequestBasic()
    {
        Console.WriteLine("Задание: получите прямой ответ без дополнительных инструкций");

        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = Prompt
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }

    private async Task<ChatResponse> RequestStepByStep()
    {
        Console.WriteLine("Задание: добавьте в промпт инструкцию: «решай пошагово»");

        var response = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = $"Реши пошагово следующую задачу: {Prompt}"
        });

        ReportPrinter.PrintSingle(response);
        return response;
    }

    private async Task<List<ChatResponse>> RequestModelGeneratedPrompt()
    {
        Console.WriteLine("Задание: попросите модель сначала составить промпт для решения задачи, а затем используйте его");

        var response1 = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = $"Подготовь промпт для решения следующей задачи: {Prompt}"
        });

        Console.WriteLine("промпт составленный нейронкой >");
        ReportPrinter.PrintSingle(response1);

        var response2 = await _client.AskFullAsync(new ChatPrompt
        {
            Prompt = response1.Content
        });

        Console.WriteLine("ответ на этот промпт >");
        ReportPrinter.PrintSingle(response2);

        return [response1, response2];
    }

    private async Task<List<ChatResponse>> RequestExpertGroup()
    {
        Console.WriteLine("Задание: создайте в промпте группу экспертов и получите решение от каждого");

        var experts = new[]
        {
            "Ты разработчик с огромным опытом в геймдеве",
            "Ты геймдизайнер, в твоем опыте много проектов в жанре RPG",
            "Ты персонаж Страшила из сказки Волшебник Изумрудного города",
            "Ты школьник 2 класса, который не любит учиться"
        };

        var responses = new List<ChatResponse>();

        foreach (var expert in experts)
        {
            Console.WriteLine(expert);

            var response = await _client.AskFullAsync(new ChatPrompt
            {
                Prompt = Prompt,
                SystemPrompt = expert
            });

            ReportPrinter.PrintSingle(response);
            responses.Add(response);
        }

        ReportPrinter.PrintSummaryTable(responses);

        var expertReportPath = Path.Combine(_reportsDir, $"report_day_3_experts_{DateTime.Now:yyyyMMdd_HHmmss}.md");
        ReportPrinter.SaveReport(responses, expertReportPath);

        return responses;
    }
}
