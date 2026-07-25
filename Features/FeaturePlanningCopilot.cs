using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft_Agent_Framework.Helpers;
using Microsoft_Agent_Framework.Prompts;

public static class FeaturePlanningCopilot
{
    public static async Task Run()
    {
        var azureClient = new AzureOpenAIClient(endpoint: AIConfig.Endpoint, credential: AIConfig.KeyCredential);
        IChatClient chatClient = azureClient.GetChatClient(AIConfig.ModelDeployment).AsIChatClient();

        AIAgent agent = chatClient.AsAIAgent(
            name: AgentInstructions.AgentName,
            instructions: AgentInstructions.CoreInstructions);

        string featureIdea = "Users should able to export their data as PDF";
        Console.WriteLine($"input : {featureIdea}");

        AgentSession agentSession = await agent.CreateSessionAsync();
        AgentResponse response = await agent.RunAsync(featureIdea, agentSession);
        Console.WriteLine($"output : {response.Text}");

    }
}