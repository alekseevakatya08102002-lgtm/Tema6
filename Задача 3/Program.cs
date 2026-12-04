using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_3
//Дана строка S. Из строки требуется удалить текст, заключенный в фигурные скобки.
//В строке может быть несколько фрагментов, заключённых в фигурные скобки.
//Возможно использование вложенных фигурных скобок, необходимо, чтобы программа это учитывала.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string S=Console.ReadLine();
            string str = "";
            foreach (char a in S)
            {
                if (a == '{' || a == '}')
                    continue;
                str=str + a;
            }
            Console.WriteLine(str);
            Console.ReadKey();
        }
    }
}
