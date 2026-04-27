using System;
using System.Text;

// --- INTERACTIVE TERMINAL ---
Console.WriteLine("Old Phone Pad Decoder Started!");
Console.WriteLine("Type your sequence (ending with #) and press Enter.");
Console.WriteLine("Type 'exit' to quit.");
Console.WriteLine(new string('-', 40));

while (true)
{
    Console.Write("Enter sequence: ");
    string? userInput = Console.ReadLine();

    // Use OrdinalIgnoreCase to avoid heap allocation from ToLower()
    if (string.IsNullOrWhiteSpace(userInput) || userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Goodbye!");
        break;
    }

    string result = KeypadDecoder.OldPhonePad(userInput);
    Console.WriteLine($"Output: {result}\n");
}

public static class KeypadDecoder
{
    public static string OldPhonePad(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        var result = new StringBuilder();
        char lastButton = '\0';
        int pressCount = 0;

        // Using ReadOnlySpan for high-performance string traversal
        ReadOnlySpan<char> chars = input.AsSpan();

        foreach (char c in chars)
        {
            // C# Switch Expression: Clean, readable, and fast
            switch (c)
            {
                case '#': // Terminator
                    return result.ToString();

                case '*': // Backspace
                    if (result.Length > 0) result.Length--;
                    ResetState(out lastButton, out pressCount);
                    break;

                case ' ': // Pause/Reset state
                    ResetState(out lastButton, out pressCount);
                    break;

                case '0' or '1' or >= '2' and <= '9': // Numeric keys
                    ProcessNumericInput(c, ref lastButton, ref pressCount, result);
                    break;

                default:
                    // Ignore invalid characters (letters, symbols, etc.)
                    break;
            }
        }

        return result.ToString();
    }

    private static void ProcessNumericInput(char c, ref char lastButton, ref int pressCount, StringBuilder result)
    {
        string? options = GetCharsForKey(c);
        if (options == null) return;

        if (c == lastButton)
        {
            // Update the existing character in the result (cycle through letters)
            pressCount++;
            int index = (pressCount - 1) % options.Length;
            result[result.Length - 1] = options[index];
        }
        else
        {
            // New button pressed: append the first character and update state
            lastButton = c;
            pressCount = 1;
            result.Append(options[0]);
        }
    }

    private static void ResetState(out char lastButton, out int pressCount)
    {
        lastButton = '\0';
        pressCount = 0;
    }

    // Switch expression for mapping is often faster than Dictionary for small sets 
    // because it can be optimized into a jump table by the JIT compiler.
    private static string? GetCharsForKey(char key) => key switch
    {
        '1' => "&' (", // Traditional T9 mapping for 1
        '2' => "ABC",
        '3' => "DEF",
        '4' => "GHI",
        '5' => "JKL",
        '6' => "MNO",
        '7' => "PQRS",
        '8' => "TUV",
        '9' => "WXYZ",
        '0' => " ",
        _   => null
    };
}