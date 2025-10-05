using System.Data;

namespace Semantic_Kernel_Demo.Steps;

public class ToolManager
{
    // Example: a simple math tool
    public string UseCalculator(string expression)
    {
        try
        {
            var result = new DataTable().Compute(expression, null);
            return $"The result of {expression} is {result}";
        }
        catch
        {
            return $"Sorry, I could not calculate {expression}";
        }
    }
}