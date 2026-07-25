

using Microsoft.Agents.AI.Workflows;
using Microsoft_Agent_Framework.Models;

namespace Microsoft_Agent_Framework.Executors
{
    public static partial class MockFeatureDesign
    {
        internal sealed partial class ProductManagerMockExecutor() : Executor<string, ProductManagerOutput>("ProductManager")
        {

            [MessageHandler]
            public override ValueTask<ProductManagerOutput> HandleAsync(
            string featureIdea, IWorkflowContext context, CancellationToken cancellationToken = default)
            {
                Console.WriteLine($"\n👔 Product Manager: received \"{featureIdea}\"");

                return ValueTask.FromResult(new ProductManagerOutput
                {
                    RefinedStory = $"[PM would refine: {featureIdea}]",
                    ReadyForArchitecture = true
                });
            }
        }

        internal sealed partial class ArchitectMockExecutor() : Executor<ProductManagerOutput, ArchitectOutput>("Architect")
        {
            [MessageHandler]
            public override ValueTask<ArchitectOutput> HandleAsync(
            ProductManagerOutput pmOutput, IWorkflowContext context, CancellationToken cancellationToken = default)
            {
                Console.WriteLine($"\n🏗️ Architect: received  \"{pmOutput.RefinedStory}\"");
                return ValueTask.FromResult(new ArchitectOutput
                {
                    TechnicalSummary = $"[Architect would plan: {pmOutput.RefinedStory}]",
                    ReadyForQA = true
                });
            }
        }

        internal sealed partial class QAMockExecutor() : Executor<ArchitectOutput, QAEngineerOutput>("QA")
        {
            [MessageHandler]
            public override ValueTask<QAEngineerOutput> HandleAsync(
            ArchitectOutput archOutput, IWorkflowContext context, CancellationToken cancellationToken = default)
            {
                Console.WriteLine($"\n🧪 QA: received \"{archOutput.TechnicalSummary}\"");
                return ValueTask.FromResult(new QAEngineerOutput
                {
                    TestStrategy = $"[QA would test: {archOutput.TechnicalSummary}]",
                    ReadyForFeatureCard = true
                });
            }
        }

        internal sealed partial class FeatureCardMockExecutor() : Executor<QAEngineerOutput, FeatureCard>("FeatureCard")
        {
            [MessageHandler]
            public override ValueTask<FeatureCard> HandleAsync(
            QAEngineerOutput qaOutput, IWorkflowContext context, CancellationToken cancellationToken = default)
            {
                Console.WriteLine($"\n📝 Feature Card: received \"{qaOutput.TestStrategy}\"");
                return ValueTask.FromResult(new FeatureCard
                {
                    FeatureId = "FEAT-MOCK-0001",
                    Title = "[Mock Feature Card]",
                    Status = "Draft"
                });
            }
        }
    }
}
