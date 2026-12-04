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
            string str = S;
            int a = 0, b=0;
            bool c=false;
            bool startS = S.Contains('{');
            bool endS = S.Contains('}');
            if (startS==true && endS==true)
            {
                
            }
            else
            {
                Console.WriteLine("В предложении нет фрагментов в фигурных скобках");
            }
            Console.ReadKey();
        }
    }
}
