using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 2

            //string word = "";
            //Console.Write("Enter a number in words (one to ten): ");
            //word = Console.ReadLine();

            //Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //    {"one", 1 },
            //    {"two", 2 },
            //    {"three", 3 },
            //    {"four", 4 },
            //    {"five", 5 },
            //    {"six", 6 },
            //    {"seven", 7 },
            //    {"eight", 8 },
            //    {"nine", 9 },
            //    {"ten", 10 }
            //};

            //word = word.ToLower();
            //if (!dict.ContainsKey(word))
            //{
            //    Console.WriteLine("Error: Unknow input!");
            //    return;
            //}
            //Console.WriteLine(dict[word]);

            // 4

            string logicalExample = "";
            Console.Write("Enter a logical value (true/false): ");
            logicalExample = Console.ReadLine();

            string[] operators = new string[] { "<", ">", "<=" , ">=", "==", "!="};
            string op = "";

            foreach (string oper in operators)
            {
                if (logicalExample.Contains(oper))
                {
                    op = oper;
                    break;
                }
            }

            string[] parts = logicalExample.Split(new string[] { op }, StringSplitOptions.None);

            bool result = false;

            switch (op)
            {
                case "<":
                    result = int.Parse(parts[0]) < int.Parse(parts[1]);
                    break;
                case ">":
                    result = int.Parse(parts[0]) > int.Parse(parts[1]);
                    break;
                case "<=":
                    result = int.Parse(parts[0]) <= int.Parse(parts[1]);
                    break;
                case ">=":
                    result = int.Parse(parts[0]) >= int.Parse(parts[1]);
                    break;
                case "==":
                    result = int.Parse(parts[0]) == int.Parse(parts[1]);
                    break;
                case "!=":
                    result = int.Parse(parts[0]) != int.Parse(parts[1]);
                    break;
                default:
                    Console.WriteLine("Error: Unknown operator!");
                    break;
            }

            Console.WriteLine($"Result: {result}");
        }
    }
}
