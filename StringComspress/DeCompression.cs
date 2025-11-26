using System;
using System.Text;

namespace StringComspress
{
    internal class DeCompression
    {
        private string Text { get; }
        public DeCompression(string text)
        {
            Text = text;
        }

        public string DeCompress()
        {
            if (string.IsNullOrEmpty(Text))
                throw new ArgumentException($"Непраильный аргумент строки", nameof(Text));

            StringBuilder sb = new StringBuilder();

            for(int i = 0;  i < Text.Length; i++)
            {
                char symbol = Text[i];
                if(!char.IsLetter(symbol))
                {
                    throw new FormatException($"Неверный формат сжатой строки '{symbol}'");
                }
                int count = ReturnCountSymbol(ref i);
                if(count > 100)
                {
                    throw new OverflowException($"Слишком большое кол-во повторов ({count}) для '{symbol}'");
                }
                sb.Append(symbol,count);
            }
            return sb.ToString();
        }

        private int ReturnCountSymbol(ref int index)
        {
            int num = 0;
            bool digits = false;
            while(index + 1 < Text.Length && char.IsDigit(Text[index + 1]))
            {
                digits = true;

                int digit = Text[index + 1] - '0';
                num = num * 10 + digit;
                if (num > int.MaxValue)
                {
                    throw new OverflowException($"Число повторов превышает int32");
                }
                index++;
            }

            if(num < 0)
            {
                throw new ArgumentOutOfRangeException($"Неверный формат строки, строка должна быть положительной");
            }
            return digits ? (int)num : 1;
        }
    }
}
