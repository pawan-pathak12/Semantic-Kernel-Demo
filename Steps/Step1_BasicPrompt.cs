using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Semantic_Kernel_Demo.Steps;

public class Step1_BasicPrompt
{
    public static async Task RunAsync()
    {
        var groqApiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");

        var builder = Kernel.CreateBuilder();
        builder.AddOpenAIChatCompletion(
            modelId: "llama-3.1-8b-instant",
            apiKey: groqApiKey,
            endpoint: new Uri("https://api.groq.com/openai/v1")
        );

        var kernel = builder.Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        Console.Write("Enter your question for Groq: ");
        string userInput = Console.ReadLine()!;

        var history = new ChatHistory();
        history.AddUserMessage(userInput);

        var response = await chat.GetChatMessageContentsAsync(history);
        Console.WriteLine("\n=== Groq replied ===");
        Console.WriteLine(response[0].Content);
        Console.WriteLine("====================");
    }
}