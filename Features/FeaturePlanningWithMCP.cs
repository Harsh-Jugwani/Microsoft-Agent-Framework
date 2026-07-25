using Azure.AI.OpenAI;
using Azure.Core.Pipeline;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft_Agent_Framework;
using Microsoft_Agent_Framework.Helpers;
using Microsoft_Agent_Framework.Prompts;
using Microsoft_Agent_Framework.Tools;
using ModelContextProtocol.Client;
using System.Text;


internal class FeaturePlanningWithMCP
{
    internal static async Task RunAsync()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Step 1: Connect to Azure OpenAI and define two tools
        var azureClient = new AzureOpenAIClient(AIConfig.Endpoint, AIConfig.KeyCredential);
        IChatClient chatClient = azureClient
            .GetChatClient(AIConfig.ModelDeployment)
            .AsIChatClient();

        var Featuretools = FeatureTools.ToolList;

        await using var mcpClient = await McpClient.CreateAsync(new ModelContextProtocol.Client.HttpClientTransport(new()
        {
            Endpoint = new Uri("https://learn.microsoft.com/api/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp
        }));

        var mcpTools = await mcpClient.ListToolsAsync();



        // Step 2: Create the agent — memory from 02 + tools (new)
        var memory = new ProjectContextMemory(chatClient);

        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = AgentInstructions.AgentName,
            ChatOptions = new()
            {
                Instructions = AgentInstructions.Compose(AgentInstructions.WithProjectContext, AgentInstructions.WithTools, AgentInstructions.WithMCPTools),
                Tools = Featuretools.Concat(mcpTools).ToList()
            },
            AIContextProviders = [memory]
        });

        // Step 3: Create session and print welcome
        AgentSession session = await agent.CreateSessionAsync();

        // Step 4: Interactive loop with streaming (builds on 02, adding tools)
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("🧑 You: ");
            Console.ResetColor();
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;
            if (input.Equals("/exit", StringComparison.OrdinalIgnoreCase)) break;

            try
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("🤖 Agent: ");
                await foreach (var update in agent.RunStreamingAsync(input, session))
                {
                    if (!string.IsNullOrEmpty(update.Text))
                        Console.Write(update.Text);
                }
                Console.ResetColor();
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n⚠️ Agent error: {ex.Message}");
            }
        }


    }
}