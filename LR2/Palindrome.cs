using System;
using System.Text;

namespace LR2.Core
{
    public class Palindrome
    {
        public string Value { get; }

        public Palindrome(string value)
        {
            Value = value ?? throw new ArgumentNullException(nameof(value));
        }

        public bool IsPalindrome()
        {
            // Убираем пробелы и знаки препинания, приводим буквы к нижнему регистру
            var builder = new StringBuilder(Value.Length);
            foreach (char symbol in Value)
            {
                if (char.IsLetterOrDigit(symbol))
                    builder.Append(char.ToLowerInvariant(symbol));
            }

            string text = builder.ToString();
            for (int i = 0; i < text.Length / 2; i++)
            {
                if (text[i] != text[text.Length - 1 - i])
                    return false;
            }

            return true;
        }
    }
}
