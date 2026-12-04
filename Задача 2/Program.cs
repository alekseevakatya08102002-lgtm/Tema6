using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_2
//Ввести с клавиатуры предложение.
//Предложение представляет собой слова, разделенные пробелом.
//Знаки препинания не используются.
//Составить программу,
//определяющую является ли строка палиндромом без учёта пробелов и регистра
//(пример палиндрома – «А роза упала на лапу Азора»).
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str1 = Console.ReadLine();
            string str2 = "", str3="";
            //убираем из начальной строки все пробелы
            string[] arrStr = str1.Split();
            foreach (string ar in arrStr)
            {
                str3 = str3+ar;
            }
            //пишем начальную строку без пробелов
            Console.WriteLine(str3);
            Console.ReadKey();
            //переводим все символы в нижний регистр
            str3 = str3.ToLower();
            Console.WriteLine(str3);
            Console.ReadKey();
            //отзеркаливаем начальную строку
            foreach (char a in str3)
            {
                str2 = a + str2;
            }
            //выводим зеркальную начальную строку
            Console.WriteLine(str2);
            Console.ReadKey();
            if (str2 == str3)
            {
                Console.WriteLine("Введенная строка является палиндромом");
            }
            else
            {
                Console.WriteLine("Введенная строка не является палиндромом");
            }
            Console.ReadKey();
        }
    }
}
