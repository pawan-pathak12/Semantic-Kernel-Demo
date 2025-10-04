using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

class Program
{
    static async Task Main()
    {
        
        #region Connecting to Groq 
        
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var apiKey = config["Groq:ApiKey"];
        var endpoint = config["Groq:Endpoint"];
        var modelId = config["Groq:ModelId"];

        var builder = Kernel.CreateBuilder(); 
        builder.AddOpenAIChatCompletion(
            modelId: modelId,
            apiKey: apiKey,
            endpoint: new Uri(endpoint)
        );

        #endregion
        
        var kernel = builder.Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        // Instead of fixed message, ask the user what they want
        Console.WriteLine("Enter your question for Groq: ");
        string userInput = Console.ReadLine()!;

        var history = new ChatHistory();
        history.AddUserMessage(userInput);

        var response = await chat.GetChatMessageContentsAsync(history);
        Console.WriteLine("\n=== Groq replied ===");
        Console.WriteLine(response[0].Content);
        Console.WriteLine("====================");
    }
}
