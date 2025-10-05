using System.Buffers;
using Semantic_Kernel_Demo.Steps;

class Program
{
    static async Task Main(string[] args)
    {
        #region Selecting Step 
        
        Console.WriteLine("Choose step to run:");
        Console.WriteLine("1 - Basic Prompt");
        Console.WriteLine("2 - Chat Loop");
        Console.WriteLine();

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await Step1_BasicPrompt.RunAsync();
                break;
            case "2":
                await Step2_ChatLoop.RunAsync();
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
        
      #endregion
     
    }
}