using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft_Agent_Framework;
using OpenAI;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.ComponentModel;

public static class AgentFactory
{
    [Description("Get the weather for a given location.")]
    static string GetWeather([Description("The location to get weather for")] string location)
    => $"The weather for {location} is 70 degrees.";
    public static AIAgent CreateFeaturePlanningAgent()
    {
        var httpClient = new HttpClient(new RawLoggingHandler());
        var openAIClient = new OpenAIClient(
            new ApiKeyCredential(AIConfig.GeminiKey),
            new OpenAIClientOptions
            {
                Endpoint = AIConfig.Endpoint,
                Transport = new HttpClientPipelineTransport(httpClient),
            });

        IChatClient chatClient = openAIClient
            .GetChatClient(AIConfig.Model)
            .AsIChatClient();

        return chatClient.AsAIAgent(
            name: AgentInstructions.AgentName,
            tools : [AIFunctionFactory.Create(GetWeather, options: new() { Name = "get_weather" })]);
    }
        
}