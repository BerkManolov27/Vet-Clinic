using System;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VetClinicConsole
{
    public static class ConsoleUI
    {
        public static void PrintHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n=== {text.ToUpper()} ===");
            Console.ResetColor();
        }

        public static void PrintSuccess(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✔ {text}");
            Console.ResetColor();
        }

        public static void PrintError(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✖ {text}");
            Console.ResetColor();
        }

        // Text input method(does not allow empty input)
        public static string GetString(string prompt, int minLength = 1)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input) && input.Length >= minLength)
                    return input;
                PrintError($"Input must be at least {minLength} characters.");
            }
        }

        // Method for entering a number with a decimal point
        public static double GetDouble(string prompt, double min = 0)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                if (double.TryParse(Console.ReadLine(), out double result) && result >= min)
                    return result;
                PrintError($"Please enter a valid number greater than {min}.");
            }
        }

        //  Menu selection method(integer)
        public static int GetInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}-{max}): ");
                if (int.TryParse(Console.ReadLine(), out int result) && result >= min && result <= max)
                    return result;
                PrintError("Invalid choice.");
            }
        }
    }
}