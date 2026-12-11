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
            string S= "В лесу {родилась {елочка} в лесу } она росла";
            Console.WriteLine(S);
            Console.ReadKey();
            string str = "", zam="";
            int a = 0, b=0;
            bool c=false;
            bool startSs = S.Contains('{');
            bool endSs = S.Contains('}');
            do
            {
                a = S.IndexOf('{');
                b = S.IndexOf('}');
                str = S.Substring(a, b - a + 1);
                Console.WriteLine(str);
                Console.ReadKey();
                c = str.Contains('{');
                while (c == true)
                {
                    zam = str.Remove(0, 1);
                    str = zam;
                    Console.WriteLine(str);
                    Console.ReadKey();
                    a = str.IndexOf('{');
                    b = str.IndexOf('}');
                    zam = str.Substring(a, b - a + 1);
                    str = zam;
                    Console.WriteLine(str);
                    Console.ReadKey();
                    //закончила тут
                    zam=str.Remove(0, 1);
                    Console.WriteLine(zam);
                    Console.ReadKey();
                    c = str.Contains('{');
                }
                zam = S.Replace(str, "");
                Console.WriteLine(zam);
                Console.ReadKey();
                S = zam;
                Console.WriteLine(S);
                Console.ReadKey();
                startSs = S.Contains('{');
                endSs = S.Contains('}');
            } while (startSs == true && endSs == true);
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
