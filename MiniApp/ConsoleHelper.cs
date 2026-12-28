namespace EmployeeManagment
{
    internal static class ConsoleHelper
    {
        public static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? throw new EndOfStreamException();
        }

        public static int ReadNumber(string message, int min, int max = 999999999)
        {
            while (true)
            {
                int number = ToNumber(ReadText(message));
                if (number >= min && number <= max)
                    return number;

                Console.WriteLine($"Enter a number from {min} to {max}.");
            }
        }
        private static int ToNumber(string text)
        {
            if (text.Length == 0 || text.Length > 9)
                return -1;

            int number = 0;
            foreach (char c in text)
            {
                if (c < '0' || c > '9')
                    return -1;

                number = number * 10 + (c - '0');
            }

            return number;
        }
    }
}
