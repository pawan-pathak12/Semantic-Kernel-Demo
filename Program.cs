using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

class Program
{
    static async Task Main()
    {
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

        var kernel = builder.Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        var response = await chat.GetChatMessageContentAsync("Hello from Groq!");
        Console.WriteLine("=== Model response ===");
        Console.WriteLine(response);
    }
}
