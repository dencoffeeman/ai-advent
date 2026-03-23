namespace ai_advent;

public class AppConfig
{
    public string? GigaChatAuthKey { get; set; } = string.Empty;
    public string? GigaChatScope { get; set; } = "GIGACHAT_API_PERS";
    public string ReportsDir { get; set; } = ".";
}

public static class ConfigReader
{
    public static AppConfig Read()
    {
        var reportsDir = Environment.GetEnvironmentVariable("REPORTS_DIR");

        AppConfig config = new AppConfig()
        {
            GigaChatAuthKey = Environment.GetEnvironmentVariable("GIGACHAT_AUTH_KEY"),
            GigaChatScope = Environment.GetEnvironmentVariable("GIGACHAT_SCOPE"),
            ReportsDir = string.IsNullOrWhiteSpace(reportsDir) ? "." : reportsDir
        };

        return config;
    }
}