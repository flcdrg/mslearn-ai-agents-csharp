// https://learn.microsoft.com/en-au/azure/ai-foundry/agents/quickstart?WT.mc_id=DOP-MVP-5001655

// Need this otherwise you get 'Reflection-based serialization has been disabled for this application' when calling CreateMessageAsync
#:property JsonSerializerIsReflectionEnabledByDefault=true

// begin-snippet: 02-add-references
#:package Azure.Identity@1.17.0
#:package Azure.AI.Agents.Persistent@1.1.0
// end-snippet
using Azure.AI.Agents.Persistent;
using Azure.Identity;

var project_endpoint = Environment.GetEnvironmentVariable("PROJECT_ENDPOINT") ?? throw new InvalidOperationException("Please set the PROJECT_ENDPOINT environment variable.");
var model_deployment = Environment.GetEnvironmentVariable("MODEL_DEPLOYMENT_NAME") ?? "gpt-4o";

// Connect to the Agent client
// begin-snippet: 02-connect-to-agent-client
var client = new PersistentAgentsClient(project_endpoint, new DefaultAzureCredential());
// end-snippet

// Upload the data file and create a CodeInterpreterTool
// begin-snippet: 02-upload-data-file
PersistentAgentFileInfo file = await client.Files.UploadFileAsync("../../Labfiles/02-build-ai-agent/Python/data.txt", PersistentAgentFilePurpose.Agents);
// end-snippet

// Define an agent that uses the CodeInterpreterTool
// begin-snippet: 02-define-agent
var tool = new CodeInterpreterToolDefinition();

var codeInterpreter = new CodeInterpreterToolResource();
codeInterpreter.FileIds.Add(file.Id);

PersistentAgent agent = await client.Administration.CreateAgentAsync(
model: model_deployment,
name: "data-agent",
instructions: "You are an AI agent that analyzes the data in the file that has been uploaded. Use Python to calculate statistical metrics as necessary.",
tools: [tool],
toolResources: new ToolResources() { CodeInterpreter = codeInterpreter }
);
// end-snippet

// Create a thread for the conversation
// begin-snippet: 02-create-thread
var thread = (await client.Threads.CreateThreadAsync()).Value;
// end-snippet

// Loop until the user types 'quit'
while (true)
{
    // Get input text
    Console.Write("Enter a prompt (or 'quit' to exit): ");
    var user_prompt = Console.ReadLine();
    if (user_prompt?.ToLower() == "quit")
    {
        break;
    }
    if (string.IsNullOrEmpty(user_prompt))
    {
        Console.WriteLine("Please enter a prompt.");
        continue;
    }

    // Send a prompt to the agent
    // begin-snippet: 02-send-prompt-to-agent
    await client.Messages.CreateMessageAsync(thread.Id, MessageRole.User, user_prompt);

    ThreadRun run = await client.Runs.CreateRunAsync(thread, agent);
    // end-snippet

    do
    {
        Thread.Sleep(TimeSpan.FromMilliseconds(500));
        run = client.Runs.GetRun(thread.Id, run.Id);
    }
    while (run.Status == RunStatus.Queued
    || run.Status == RunStatus.InProgress
    || run.Status == RunStatus.RequiresAction);

    // Check the run status for failures
    // begin-snippet: 02-check-run-status
    if (run.Status == RunStatus.Failed)
    {
        Console.WriteLine($"Run failed: {run.LastError.Message}");
        continue;
    }
    // end-snippet

    // Show the latest response from the agent
    // begin-snippet: 02-show-latest-response
    var messages = client.Messages.GetMessages(thread.Id, run.Id, order: ListSortOrder.Descending);

    foreach (var threadMessage in messages)
    {
        if (threadMessage.Role == MessageRole.Agent)
        {
            foreach (var content in threadMessage.ContentItems)
            {
                if (content is MessageTextContent textContent)
                {
                    Console.WriteLine($"Agent: {textContent.Text}");
                }
            }
            break;
        }
    }
    // end-snippet
}

// Get the conversation history
// begin-snippet: 02-get-conversation-history
Console.WriteLine();
Console.WriteLine("Conversation Log:");
var allMessages = client.Messages.GetMessages(thread.Id, order: ListSortOrder.Ascending);

foreach (var threadMessage in allMessages)
{
    foreach (var content in threadMessage.ContentItems)
    {
        if (content is MessageTextContent textContent)
        {
            Console.WriteLine($"{threadMessage.Role}: {textContent.Text}");
        }
    }
}
// end-snippet

// Clean up
// begin-snippet: 02-clean-up
client.Threads.DeleteThread(thread.Id);
client.Administration.DeleteAgent(agent.Id);
// end-snippet
