using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft_Agent_Framework;
using Microsoft_Agent_Framework.Helpers;
using Microsoft_Agent_Framework.Prompts;
using Microsoft_Agent_Framework.Tools;

internal static class FeaturePlanningWithTools
{
    internal static async Task RunAsync()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Step 1: Connect to Azure OpenAI
        var azureClient = new AzureOpenAIClient(AIConfig.Endpoint, AIConfig.KeyCredential);
        IChatClient chatClient = azureClient
            .GetChatClient(AIConfig.ModelDeployment)
                .AsIChatClient();

        // Step 2: Create the agent — just a chat client + a system prompt
        var memory = new ProjectContextMemory(chatClient);
        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = AgentInstructions.AgentName,
            ChatOptions = new()
            {
                Instructions = AgentInstructions.Compose(AgentInstructions.WithTools),
                Tools = FeatureTools.ToolList
            },
            AIContextProviders = [memory]
        }
        );

        // Step 3: Start the conversation

        while (true)
        {
            string userInput = Console.ReadLine();
            Console.WriteLine();
            if (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("Exiting...");
                break;
            }
            await foreach (var response in agent.RunStreamingAsync(userInput))
            {
                Console.Write(response.Text);
            }
        }
    }
}