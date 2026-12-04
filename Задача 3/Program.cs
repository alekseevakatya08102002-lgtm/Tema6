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
            do
            {
                a = str.IndexOf('{');
                b = str.IndexOf('}');
                str=S.Substring(a,b-a+1);
                c = str.Contains('{');
                if (c==true)
                {
                    
                }
            } while (a > -1 && b > -1);
            Console.WriteLine(a);
            Console.WriteLine(str);
            Console.ReadKey();
        }
    }
}
