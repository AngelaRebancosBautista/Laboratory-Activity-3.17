using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> uniqueWords = new List<string>();
            int numberOfSentences = 5;

            Console.WriteLine("Enter 5 different sentences");

            for (int i = 0; i < numberOfSentences; i++)
            {
                Console.Write($"Sentence {i + 1}: ");
                string sentence = Console.ReadLine();

                string[] words = sentence.Split(new char[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var word in words)
                {
                    string lowerWord = word.ToLower();
                    if (!uniqueWords.Contains(lowerWord))
                    {
                        uniqueWords.Add(lowerWord);
                    }
                }
            }
            uniqueWords.Sort();

            Console.WriteLine($"\nTotal unique word count: {uniqueWords.Count}");
            Console.WriteLine("Unique words:");
            foreach (var word in uniqueWords)
            {
                Console.WriteLine(word);
            }
        }
    }
}
