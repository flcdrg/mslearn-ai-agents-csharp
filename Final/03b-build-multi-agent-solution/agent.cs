// https://learn.microsoft.com/en-au/azure/ai-foundry/agents/quickstart?WT.mc_id=DOP-MVP-5001655

// begin-snippet: 03b-add-references
#:package Azure.Identity@1.17.0
#:package Azure.AI.OpenAI@2.1.0
#:package Microsoft.Extensions.AI.OpenAI@9.9.1-preview.1.25474.6
#:package Microsoft.Agents.AI.OpenAI@1.0.0-preview.251009.1

// end-snippet
using System.ClientModel;
using System.ClientModel.Primitives;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var project_endpoint = new Uri(Environment.GetEnvironmentVariable("AZURE_FOUNDRY_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("Please set the AZURE_FOUNDRY_OPENAI_ENDPOINT environment variable."));
var apiKey = Environment.GetEnvironmentVariable("AZURE_FOUNDRY_OPENAI_APIKEY");
var model_deployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-4o";

// Ensure that you have the "/openai/v1/" path in the URL, since this is required when using the OpenAI SDK to access Azure Foundry models
// https://github.com/microsoft/agent-framework/blob/main/dotnet/samples/GettingStarted/AgentProviders/Agent_With_AzureFoundryModel/README.md
if (!project_endpoint.AbsolutePath.EndsWith("/openai/v1/"))
{
    project_endpoint = new Uri(project_endpoint, "/openai/v1/");
}

// Clear the console
Console.Clear();

// Connect to the Agent client
// begin-snippet: 03b-connect-to-agent-client
OpenAIClientOptions clientOptions = new()
{
    Endpoint = project_endpoint
};

#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
OpenAIClient client = string.IsNullOrWhiteSpace(apiKey)
    ? new OpenAIClient(new BearerTokenPolicy(new AzureCliCredential(), "https://ai.azure.com/.default"), clientOptions)
    : new OpenAIClient(new ApiKeyCredential(apiKey), clientOptions);
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
// end-snippet

var chatClient = client.GetChatClient(model_deployment);

// Create an agent to prioritize support tickets
// begin-snippet: 03b-agent-prioritize-support-tickets
const string priority_agent_name = "priority_agent";

AIAgent priority_agent = chatClient
    .CreateAIAgent(
    new ChatClientAgentOptions
    {
        Name = priority_agent_name,
        Instructions = @"Assess how urgent a ticket is based on its description.

Respond with one of the following levels:
- High: User-facing or blocking issues
- Medium: Time-sensitive but not breaking anything
- Low: Cosmetic or non-urgent tasks

Only output the urgency level and a very brief explanation.",
        Description = "Assess the priority of a ticket"
    }
);
// end-snippet

// Create an agent to assign tickets to the appropriate team
// begin-snippet: 03b-agent-assign-support-tickets
const string assignment_agent_name = "team_agent";
AIAgent team_agent = chatClient
    .CreateAIAgent(
    new ChatClientAgentOptions
    {
        Name = assignment_agent_name,
        Instructions = @"Decide which team should own each ticket.

   Choose from the following teams:
   - Frontend
   - Backend
   - Infrastructure
   - Marketing

   Base your answer on the content of the ticket. Respond with the team name and a very brief explanation.",
        Description = "Determines which team should take the ticket"
    });
// end-snippet

// Create an agent to estimate effort for a support ticket
// begin-snippet: 03b-agent-estimate-effort-support-tickets
const string effort_agent_name = "effort_agent";

AIAgent effort_agent = chatClient
    .CreateAIAgent(
    new ChatClientAgentOptions
    {
        Name = effort_agent_name,
        Instructions = @"Estimate how much work each ticket will require.

Use the following scale:
- Small: Can be completed in a day
- Medium: 2-3 days of work
- Large: Multi-day or cross-team effort

Base your estimate on the complexity implied by the ticket. Respond with the effort level and a brief justification.",
        Description = "Determines the effort required to complete the ticket"
    });
// end-snippet

// Create an agent to triage support ticket processing by using connected agents
// begin-snippet: 03b-agent-triage-support-tickets
const string triage_agent_name = "triage-agent";
AIAgent triage_client = chatClient
    .CreateAIAgent(
    new ChatClientAgentOptions
    {
        Name = triage_agent_name,
        Instructions = @"Triage the given ticket. Use the connected tools to determine the ticket's priority, 
which team it should be assigned to, and how much effort it may take.",
        Description = "Triage support tickets by using connected agents",
        ChatMessageStoreFactory = ctx => new InMemoryChatMessageStore(),
        ChatOptions = new ChatOptions
        {
            Tools =
            [
                priority_agent.AsAIFunction(),
                team_agent.AsAIFunction(),
                effort_agent.AsAIFunction()
            ]
        }
    }
);

// Create a thread for the conversation
// begin-snippet: 03b-create-thread
AgentThread thread = triage_client.GetNewThread();
// end-snippet

Console.Write("What's the support problem you need to resolve? ");
var user_prompt = Console.ReadLine();

// Send a prompt to the agent
// begin-snippet: 03b-send-prompt-to-agent
var update = await triage_client.RunAsync(user_prompt, thread);
// end-snippet

// Show the latest response from the agent
// begin-snippet: 03b-show-latest-response
Console.WriteLine(update);
// end-snippet
