using Microsoft.Agents.AI.Workflows;
using Microsoft_Agent_Framework.Executors;
using Microsoft_Agent_Framework.Models;

internal static class FeatureWorkflow
{
    internal static async Task ExecuteAsync()
    {
        Executor productManagerExecutor = new MockFeatureDesign.ProductManagerMockExecutor();
        Executor architechExecutor = new MockFeatureDesign.ArchitectMockExecutor();
        Executor qa = new MockFeatureDesign.QAMockExecutor();
        Executor featurecard = new MockFeatureDesign.FeatureCardMockExecutor();

        var workflow = new WorkflowBuilder(productManagerExecutor)
            .AddEdge(productManagerExecutor, architechExecutor)
            .AddEdge(architechExecutor, qa)
            .AddEdge(qa, featurecard)
            .WithOutputFrom(featurecard)
            .WithName("Feature Workflow")
            .Build();
        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, "Create the feature for toggling Light and Dark Modes");
        FeatureCard? finalCard = null;
        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorInvokedEvent invoked:
                    Console.WriteLine($"Workflow started: {invoked.ExecutorId}");
                    break;
                case ExecutorCompletedEvent completed:
                    Console.WriteLine($"Workflow completed: {completed.ExecutorId}");
                    break;
                case ExecutorFailedEvent failed:
                    Console.WriteLine($"Workflow failed: {failed.ExecutorId}");
                    break;
                case WorkflowOutputEvent output when output.Data is FeatureCard card:
                    finalCard = card;
                    break;
            }
        }

    }
}