using System;

class Program
{
    static void Main()
    {
        // This is the statement you're asking about
        var a = int.MaxValue * int.MaxValue;
        Console.WriteLine($"int.MaxValue * int.MaxValue = {a}");
        Console.WriteLine($"int.MaxValue = {int.MaxValue}");
        Console.WriteLine($"Expected result (if no overflow): {long.MaxValue}");
        Console.WriteLine($"Actual result: {a}");
        
        // Let's also check what happens with checked context
        try
        {
            checked
            {
                var b = int.MaxValue * int.MaxValue;
                Console.WriteLine($"Checked: int.MaxValue * int.MaxValue = {b}");
            }
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Checked overflow exception: {ex.Message}");
        }
        
        // Let's see what the actual calculation would be
        long maxValue = int.MaxValue;
        long result = maxValue * maxValue;
        Console.WriteLine($"Using long: {maxValue} * {maxValue} = {result}");
    }
}