using System;

class Program
{
    static void Main()
    {
        // The number in question
        ulong testNumber = 4707442744860274760UL;
        
        // Check ulong limits
        Console.WriteLine($"Test number: {testNumber}");
        Console.WriteLine($"UInt64.MaxValue: {UInt64.MaxValue}");
        Console.WriteLine($"UInt64.MinValue: {UInt64.MinValue}");
        
        // Check if the number is within range
        bool canStore = testNumber >= UInt64.MinValue && testNumber <= UInt64.MaxValue;
        Console.WriteLine($"Can store in ulong? {canStore}");
        
        // Show the difference from max value
        ulong difference = UInt64.MaxValue - testNumber;
        Console.WriteLine($"Difference from max value: {difference}");
        
        // Test actual storage and retrieval
        ulong stored = testNumber;
        Console.WriteLine($"Stored value: {stored}");
        Console.WriteLine($"Values are equal? {testNumber == stored}");
        
        // Show binary representation info
        Console.WriteLine($"\nBinary representation:");
        Console.WriteLine($"Number of bits: {64}");
        Console.WriteLine($"Max value in binary: {Convert.ToString((long)UInt64.MaxValue, 2)}");
        Console.WriteLine($"Test number in binary: {Convert.ToString((long)testNumber, 2)}");
        
        // Check if it's a valid ulong literal
        Console.WriteLine($"\nLiteral test:");
        Console.WriteLine($"4707442744860274760UL is valid: {4707442744860274760UL == testNumber}");
    }
}