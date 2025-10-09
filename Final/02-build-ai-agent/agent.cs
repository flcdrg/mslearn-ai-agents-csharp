#:package Azure.Identity@1.17.0
#:package Azure.AI.Projects@1.0.0

using Azure.AI.Projects;
using Azure.Identity;

var project_endpoint = Environment.GetEnvironmentVariable("PROJECT_ENDPOINT") ?? throw new InvalidOperationException("Please set the PROJECT_ENDPOINT environment variable.");
var model_deployment = Environment.GetEnvironmentVariable("MODEL_DEPLOYMENT_NAME") ?? throw new InvalidOperationException("Please set the MODEL_DEPLOYMENT_NAME environment variable.");

// Connect to the Agent client
var client = new AIProjectClient(new Uri(project_endpoint), new DefaultAzureCredential());

// Upload the data file and create a CodeInterpreterTool
// Define an agent that uses the CodeInterpreterTool
// Create a thread for the conversation

// Loop until the user types 'quit'
while (true)
{
    // Get input text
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


    // Check the run status for failures
    // Show the latest response from the agent

}
// Get the conversation history


// Clean up