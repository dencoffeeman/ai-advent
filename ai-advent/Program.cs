using ai_advent;
using ai_advent.Tasks;

var config = ConfigReader.Read();

if (string.IsNullOrWhiteSpace(config.GigaChatAuthKey))
{
    Console.Error.WriteLine("Нужна переменная окружения GIGACHAT_AUTH_KEY.");
    return 1;
}

using var gigaChat = new GigaChatClient(config.GigaChatAuthKey, config.GigaChatScope);

Console.WriteLine("GigaChat клиент готов.");
Console.WriteLine();

// await new TaskDay1(gigaChat, config.ReportsDir).RunAsync();
// await new TaskDay2(gigaChat, config.ReportsDir).RunAsync();
// await new TaskDay3(gigaChat, config.ReportsDir).RunAsync();
// await new TaskDay4(gigaChat, config.ReportsDir).RunAsync();
// await new TaskDay5(gigaChat, config.ReportsDir).RunAsync();

var agent = new GigaChatAgent(gigaChat, systemPrompt: "Ты — полезный ассистент. Отвечай кратко и по делу.");
// await new TaskDay6(agent).RunAsync();
// await new TaskDay7(agent, config.ReportsDir).RunAsync();
await new TaskDay8(agent, config.ReportsDir).RunAsync();

return 0;
