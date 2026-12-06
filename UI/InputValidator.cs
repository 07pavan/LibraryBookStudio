namespace LibraryBookStudio.UI
{
    public static class InputValidator
    {
        public static string GetValidString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                ShowError("Input cannot be empty. Please try again.");
            }
        }

        public static int GetValidPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int number) && number > 0)
                {
                    return number;
                }

                ShowError("Invalid input. Please enter a positive whole number.");
            }
        }

        public static int GetIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                int number = GetValidPositiveInt(prompt);
                if (number >= min && number <= max)
                {
                    return number;
                }

                ShowError($"Please enter a number between {min} and {max}.");
            }
        }

        public static bool GetYesOrNo(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (y/n): ");
                string? input = Console.ReadLine()?.Trim().ToLower();

                if (input == "y" || input == "yes")
                {
                    return true;
                }
                if (input == "n" || input == "no")
                {
                    return false;
                }

                ShowError("Please type 'y' or 'n'.");
            }
        }

        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCESS] {message}");
            Console.ResetColor();
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] {message}");
            Console.ResetColor();
        }
    }
}
