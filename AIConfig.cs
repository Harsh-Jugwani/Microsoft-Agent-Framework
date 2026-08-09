namespace Microsoft_Agent_Framework;

public static class AIConfig
{
    public static string GeminiKey =>
        Environment.GetEnvironmentVariable("GEMINI_KEY")
        ?? throw new InvalidOperationException(
            "GEMINI_KEY environment variable is not set.");

    public static Uri Endpoint =>
        new Uri("https://generativelanguage.googleapis.com/v1beta/openai/");

    public static string Model =>
        "gemini-2.5-flash-lite";
}