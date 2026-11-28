using System;

namespace DocumentsLibrary
{
    public static class InputHelper
    {
        public static int ReadInt(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                var isParsed = int.TryParse(input, out var value);
                if (isParsed && value >= minValue && value <= maxValue)
                    return value;

                Console.WriteLine($"Введите целое число от {minValue} до {maxValue}.");
            }
        }

        public static double ReadDouble(string prompt, double minValue)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                var isParsed = double.TryParse(input, out var value);
                if (isParsed && value >= minValue)
                    return value;

                Console.WriteLine($"Введите число не меньше {minValue}.");
            }
        }

        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Строка не может быть пустой.");
            }
        }
    }
}