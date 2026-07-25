using Azure;

namespace Microsoft_Agent_Framework.Helpers;

public static class AIConfig
{
    private static readonly Lazy<(Uri Endpoint, AzureKeyCredential KeyCredential)> s_values =
        new(() =>
        {
            var endpoint = Environment.GetEnvironmentVariable("OPENAI_ENDPOINT");
            var key = Environment.GetEnvironmentVariable("GITHUB_TOKEN");

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException(
                    "Environment variables 'OPENAI_ENDPOINT' and 'GITHUB_TOKEN' must be set.");
            }

            return (new Uri(endpoint), new AzureKeyCredential(key));
        }, isThreadSafe: true);

    public static Uri Endpoint => s_values.Value.Endpoint;
    public static AzureKeyCredential KeyCredential => s_values.Value.KeyCredential;
    public static string ModelDeployment => "gpt-4o";
    public static (Uri Endpoint, AzureKeyCredential KeyCredential) GetValues() => s_values.Value;
}
