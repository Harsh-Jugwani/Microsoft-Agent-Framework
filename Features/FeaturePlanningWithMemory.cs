using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft_Agent_Framework;
using Microsoft_Agent_Framework.Helpers;
using Microsoft_Agent_Framework.Prompts;
public static class FeaturePlanningWithMemory
{
    public static async Task RunAsync()
    {
        var azureClient = new AzureOpenAIClient(endpoint: AIConfig.Endpoint, credential: AIConfig.KeyCredential);
        IChatClient chatClient = azureClient.GetChatClient(AIConfig.ModelDeployment).AsIChatClient();
        var memory = new ProjectContextMemory(chatClient);
        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = AgentInstructions.AgentName,
            ChatOptions = new ChatOptions
            {
                Instructions = AgentInstructions.Compose(AgentInstructions.WithProjectContext),
            },
            AIContextProviders = [memory],
        });
        AgentSession session = await agent.CreateSessionAsync();
        string? input = String.Empty;
        while (true)
        {
            Console.WriteLine("Input : ");
            input = Console.ReadLine();
            if (input?.ToLower() == "exit") break;
            try
            {
                await foreach (var update in agent.RunStreamingAsync(input, session))
                {
                    if (update != null)
                        Console.Write(update.Text);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}