using System.Text;
using ai_advent.GigaChatApi;

namespace ai_advent;

public static class ReportPrinter
{
    public static void PrintSingle(ChatResponse r)
    {
        var label = r.Temperature.HasValue
            ? $"  Модель: {r.Model}  |  temperature: {r.Temperature}"
            : $"  Модель: {r.Model}";

        Console.WriteLine(new string('=', 60));
        Console.WriteLine(label);
        Console.WriteLine(new string('=', 60));
        Console.WriteLine(r.Content);
        Console.WriteLine();
        Console.WriteLine($"  ⏱  Время ответа:    {r.Elapsed.TotalSeconds:F2} сек");
        Console.WriteLine($"  📥 Токены запроса:   {r.PromptTokens}");
        Console.WriteLine($"  📤 Токены ответа:    {r.CompletionTokens}");
        Console.WriteLine($"  📊 Всего токенов:    {r.TotalTokens}");
        Console.WriteLine($"  💰 Стоимость:        {r.Cost:F4} руб.");
        Console.WriteLine();
    }

    public static void PrintSummaryTable(List<ChatResponse> results)
    {
        if (results.Count == 0) return;

        Console.WriteLine();
        Console.WriteLine(new string('=', 80));
        Console.WriteLine("  СРАВНИТЕЛЬНАЯ ТАБЛИЦА");
        Console.WriteLine(new string('=', 80));
        Console.WriteLine(string.Format("  {0,-16} {1,12} {2,8} {3,8} {4,8} {5,12}",
            "Модель", "Время (сек)", "Prompt", "Compl.", "Всего", "Стоимость"));
        Console.WriteLine(new string('-', 80));

        foreach (var r in results)
        {
            Console.WriteLine(
                $"  {r.Model,-16} {r.Elapsed.TotalSeconds,12:F2} {r.PromptTokens,8} {r.CompletionTokens,8} {r.TotalTokens,8} {r.Cost,11:F4} ₽");
        }

        Console.WriteLine(new string('-', 80));

        var fastest = results.MinBy(r => r.Elapsed)!;
        var cheapest = results.MinBy(r => r.Cost)!;
        var leastTokens = results.MinBy(r => r.TotalTokens)!;

        Console.WriteLine();
        Console.WriteLine($"  🏆 Самая быстрая:       {fastest.Model} ({fastest.Elapsed.TotalSeconds:F2} сек)");
        Console.WriteLine($"  🏆 Самая дешёвая:       {cheapest.Model} ({cheapest.Cost:F4} руб.)");
        Console.WriteLine($"  🏆 Меньше всего токенов: {leastTokens.Model} ({leastTokens.TotalTokens} токенов)");
        Console.WriteLine();
    }

    public static void SaveReport(List<ChatResponse> results, string path, bool includeSummaryTable = true)
    {
        if (results.Count == 0) return;

        var sb = new StringBuilder();
        sb.AppendLine($"# Отчёт GigaChat — {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine();

        for (var i = 0; i < results.Count; i++)
        {
            var r = results[i];
            var header = r.Temperature.HasValue
                ? $"## {i + 1}. Модель: {r.Model} | temperature: {r.Temperature}"
                : $"## {i + 1}. Модель: {r.Model}";

            sb.AppendLine(header);
            sb.AppendLine();
            sb.AppendLine("### Промпт");
            sb.AppendLine();
            sb.AppendLine($"> {r.Prompt.Replace("\n", "\n> ")}");
            sb.AppendLine();
            sb.AppendLine("### Ответ");
            sb.AppendLine();
            sb.AppendLine(r.Content);
            sb.AppendLine();
            sb.AppendLine("### Метрики");
            sb.AppendLine();
            sb.AppendLine($"| Параметр | Значение |");
            sb.AppendLine($"|---|---|");
            sb.AppendLine($"| Время ответа | {r.Elapsed.TotalSeconds:F2} сек |");
            sb.AppendLine($"| Токены запроса | {r.PromptTokens} |");
            sb.AppendLine($"| Токены ответа | {r.CompletionTokens} |");
            sb.AppendLine($"| Всего токенов | {r.TotalTokens} |");
            sb.AppendLine($"| Стоимость | {r.Cost:F4} руб. |");
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
        }

        if (includeSummaryTable)
        {
            sb.AppendLine("## Сравнительная таблица");
            sb.AppendLine();
            sb.AppendLine("| Модель | Время (сек) | Prompt | Compl. | Всего | Стоимость |");
            sb.AppendLine("|---|---:|---:|---:|---:|---:|");

            foreach (var r in results)
            {
                sb.AppendLine($"| {r.Model} | {r.Elapsed.TotalSeconds:F2} | {r.PromptTokens} | {r.CompletionTokens} | {r.TotalTokens} | {r.Cost:F4} ₽ |");
            }

            sb.AppendLine();

            var fastest = results.MinBy(r => r.Elapsed)!;
            var cheapest = results.MinBy(r => r.Cost)!;
            var leastTokens = results.MinBy(r => r.TotalTokens)!;

            sb.AppendLine($"- **Самая быстрая:** {fastest.Model} ({fastest.Elapsed.TotalSeconds:F2} сек)");
            sb.AppendLine($"- **Самая дешёвая:** {cheapest.Model} ({cheapest.Cost:F4} руб.)");
            sb.AppendLine($"- **Меньше всего токенов:** {leastTokens.Model} ({leastTokens.TotalTokens} токенов)");
            sb.AppendLine();
        }

        File.WriteAllText(path, sb.ToString());
        Console.WriteLine($"Отчёт сохранён: {Path.GetFullPath(path)}");
    }
}
