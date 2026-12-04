using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_1
//Ввести с клавиатуры предложение.
//Предложение представляет собой слова, разделенные пробелом.
//Знаки препинания не используются.
//Найти самое длинное слово в строке.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            string[] sArr = s.Split();
            string max = "";
            foreach (string a in sArr)
            {
                if (a.Length> max.Length)
                {
                    max = a;
                }
            }
            Console.WriteLine(max);
            Console.ReadKey();
        }
    }
}
