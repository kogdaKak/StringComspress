using System;

namespace StringComspress
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "aaabbcccdde";
            Compression compression = new Compression(text);
            Console.WriteLine("Введите текст или оставьте поле пустым");
            string compressionText = compression.Compress(Console.ReadLine());
            Console.WriteLine(compressionText);

            DeCompression deCompression = new DeCompression(compressionText);
            Console.WriteLine(deCompression.DeCompress());
        }
    }
}
