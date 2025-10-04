using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Semantic_Kernel_Demo.Steps;

public class Step2_ChatLoop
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

        var history = new ChatHistory();
        Console.WriteLine("🤖 Groq Chatbot is ready! Type 'exit' to quit.\n");

        while (true)
        {
            Console.Write("You: ");
            string userInput = Console.ReadLine()!;

            if (string.IsNullOrWhiteSpace(userInput) || userInput.ToLower() == "exit")
                break;

            history.AddUserMessage(userInput);

            var response = await chat.GetChatMessageContentsAsync(history);
            string aiReply = response[0].Content ?? "(no reply)";
            history.AddAssistantMessage(aiReply);

            Console.WriteLine($"Groq: {aiReply}\n");
        }
    }
}