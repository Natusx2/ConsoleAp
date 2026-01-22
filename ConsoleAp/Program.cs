using System.Text;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TASK 5
            Console.WriteLine("TASK 5: Find a word by its number and print its first letter");

            Console.Write("Enter a text: ");
            string text = Console.ReadLine();

            Console.Write("Enter word number (starting from 1): ");
            int number = int.Parse(Console.ReadLine());


            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (number < 1 || number > words.Length)
            {
                Console.WriteLine("Invalid word number!");
            }
            else
            {
                string word = words[number - 1];
                Console.WriteLine($"Word #{number}: {word}");
                Console.WriteLine($"First letter: {word[0]}");
            }

            Console.WriteLine();


            //TASK 6
            Console.WriteLine("TASK 6: Replace spaces with '*' and remove extra spaces");

            Console.Write("Enter a string: ");
            string input = Console.ReadLine();


            string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string result = string.Join("*", parts);

            Console.WriteLine("Result:");
            Console.WriteLine(result);

            Console.WriteLine();


            //TASK 7
            Console.WriteLine("TASK 7: Enter words until a word ends with '.' (use StringBuilder)");

            StringBuilder sb = new StringBuilder();

            while (true)
            {
                Console.Write("Enter a word: ");
                string word = Console.ReadLine();

                if (sb.Length > 0)
                    sb.Append(", ");

                if (word.EndsWith("."))
                {
                    sb.Append(word.Substring(0, word.Length - 1));
                    break;
                }
                else
                {
                    sb.Append(word);
                }
            }

            Console.WriteLine("Final string:");
            Console.WriteLine(sb.ToString());
        }
    }
}
