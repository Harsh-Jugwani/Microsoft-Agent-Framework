using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;
using Microsoft_Agent_Framework;

public static class FeaturePlanningCopilot
{
    public static async Task Run()
    {
        var openAIClient = new OpenAIClient(
            new ApiKeyCredential(AIConfig.GeminiKey),
            new OpenAIClientOptions
            {
                Endpoint = AIConfig.Endpoint
            });

        var chatClient = openAIClient
            .GetChatClient(AIConfig.Model)
            .AsIChatClient();

        AIAgent agent = chatClient.AsAIAgent(
            name: AgentInstructions.AgentName,
            instructions: AgentInstructions.CoreInstructions);

        string featureIdea =
            "Users should able to export their data as PDF";

        Console.WriteLine($"input : {featureIdea}");

        AgentSession agentSession =
            await agent.CreateSessionAsync();

        AgentResponse response =
            await agent.RunAsync(featureIdea, agentSession);

        Console.WriteLine($"output : {response.Text}");
    }
}