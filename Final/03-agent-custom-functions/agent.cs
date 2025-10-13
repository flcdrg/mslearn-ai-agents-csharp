// https://learn.microsoft.com/en-au/azure/ai-foundry/agents/quickstart?WT.mc_id=DOP-MVP-5001655

// Need this otherwise you get 'Reflection-based serialization has been disabled for this application' when calling CreateMessageAsync
#:property JsonSerializerIsReflectionEnabledByDefault=true

// begin-snippet: 03-add-references
#:package Azure.Identity@1.17.0
#:package Azure.AI.OpenAI@2.1.0
#:package Microsoft.Extensions.AI.OpenAI@9.9.1-preview.1.25474.6
#:package Microsoft.Agents.AI.OpenAI@1.0.0-preview.251009.1

// end-snippet
using System.ComponentModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var project_endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("Please set the AZURE_OPENAI_ENDPOINT environment variable.");
var model_deployment = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-4o";

// Clear the console
Console.Clear();

[Description("Get the weather for a given location.")]
static string GetWeather([Description("The location to get the weather for.")] string location)
{
    // In a real implementation, you would call a weather API here.
    return $"The weather in {location} is sunny with a high of 35°C and a low of 25°C.";
}

// Connect to the Agent client
// begin-snippet: 03-connect-to-agent-client
AzureOpenAIClient azureClient = new(
    new Uri(project_endpoint),
    new AzureCliCredential());
// end-snippet

// # Define an agent that can use the custom functions
// begin-snippet: 03-use-custom-functions
var client = azureClient.GetChatClient(model_deployment);

AIAgent agent = client.CreateAIAgent(
    new ChatClientAgentOptions
    {
        Instructions = "You are a helpful assistant",
        ChatMessageStoreFactory = ctx => new InMemoryChatMessageStore(),
        ChatOptions = new ChatOptions
        {
            Tools = [AIFunctionFactory.Create(GetWeather)]
        }
    }
    );


// end-snippet

// Create a thread for the conversation
// begin-snippet: 03-create-thread
AgentThread thread = agent.GetNewThread();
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
    // begin-snippet: 03-send-prompt-to-agent
    var update = await agent.RunAsync(user_prompt, thread);
    // end-snippet

    // Show the latest response from the agent
    // begin-snippet: 02-show-latest-response
    Console.WriteLine(update);
    // end-snippet
}

// Get the conversation history
// begin-snippet: 03-get-conversation-history
var chatHistory = thread.GetService<IList<ChatMessage>>();
if (chatHistory is not null)
    foreach (var message in chatHistory)
    {
        Console.WriteLine($"{message.Role}: {message.Text}");
    }
// end-snippet

