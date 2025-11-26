using System;
using System.Text;

namespace StringComspress
{
    internal class Compression
    {
        private string Text { get; }
        public Compression(string text)
        {
            Text = text;
        }

        public Compression()
        {
            
        }

        public string Compress(string text = null)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                if (string.IsNullOrWhiteSpace(Text))
                {
                    throw new ArgumentException($"Пустая строка", nameof(Text));
                }
                text = Text;
            }
            StringBuilder sb = new StringBuilder();
            int count = 1;

            for(int i = 1; i <= text.Length; i++)
            {
                char c = text[i-1];
                if (!char.IsLetter(c))
                {
                    throw new FormatException($"Неверный формат указаной строки '{c}'");
                }
                bool isEnd = i == text.Length || text[i] != text[i - 1];

                if(isEnd)
                {
                    AppendGroup(sb, text[i - 1], count);
                    count = 1;
                }
                else
                {
                    count++;
                }
            }
            return sb.ToString();
        }

        private void AppendGroup(StringBuilder sb, char symbol, int count)
        {
            if(count < 0)
            {
                throw new ArgumentOutOfRangeException($"Неверный формат строки, строка должна быть положительной");
            }
            sb.Append(symbol);
            if(count > 1)
            {
                sb.Append(count);
            }
        }
    }
}
