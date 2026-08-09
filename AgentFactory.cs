using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft_Agent_Framework;
using OpenAI;
using System.ClientModel;

public static class AgentFactory
{
    public static AIAgent CreateFeaturePlanningAgent()
    {
        var openAIClient = new OpenAIClient(
            new ApiKeyCredential(AIConfig.GeminiKey),
            new OpenAIClientOptions
            {
                Endpoint = AIConfig.Endpoint
            });

        IChatClient chatClient = openAIClient
            .GetChatClient(AIConfig.Model)
            .AsIChatClient();

        return chatClient.AsAIAgent(
            name: AgentInstructions.AgentName,
            instructions: AgentInstructions.CoreInstructions);
    }
}