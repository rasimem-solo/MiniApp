namespace EmployeeManagment
{
    internal static class TextHelper
    {
        public static int CountCharacters(string text)
        {
            if (text == null)
                return 0;

            int count = 0;
            foreach (char c in text)
            {
                if (c != ' ' && c != '\t')
                    count++;
            }

            return count;
        }

        public static string GetPrefix(string text)
        {
            string prefix = "";
            foreach (char c in text)
            {
                if (c == ' ' || c == '\t')
                    continue;

                prefix += ToUpperLetter(c);

                if (prefix.Length == 2)
                    break;
            }

            return prefix;
        }

        public static bool AreEqual(string first, string second)
        {
            if (first == null || second == null)
                return false;

            return first.Length == second.Length && Contains(first, second);
        }

        public static bool Contains(string text, string search)
        {
            if (text == null || search == null)
                return false;

            for (int i = 0; i <= text.Length - search.Length; i++)
            {
                int matched = 0;
                while (matched < search.Length
                    && ToUpperLetter(text[i + matched]) == ToUpperLetter(search[matched]))
                {
                    matched++;
                }

                if (matched == search.Length)
                    return true;
            }

            return false;
        }

        private static char ToUpperLetter(char c)
        {
            if (c >= 'a' && c <= 'z')
                return (char)(c - 'a' + 'A');

            switch (c)
            {
                case 'ə': return 'Ə';
                case 'ı': return 'I';
                case 'ö': return 'Ö';
                case 'ü': return 'Ü';
                case 'ğ': return 'Ğ';
                case 'ş': return 'Ş';
                case 'ç': return 'Ç';
                default: return c;
            }
        }
    }
}
