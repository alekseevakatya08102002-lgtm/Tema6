using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_3_Проба_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string S = "В лесу {родилась {елочка} в лесу } она росла";
            Console.WriteLine(S);
            Console.ReadKey();
            string str = "", zam = "";
            int a = 0, b = 0;
            bool c = false;
            bool startSs = S.Contains('{');
            bool endSs = S.Contains('}');
            string[] SArr = S.Split();
            
        }
    }
}
