using System;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace Task9Level3_UrlChecker
{
    internal class Program
    {
       // 9. Работа с регулярными выражениями(уровень 3)
       //11. Проверить, является ли строка корректным URL.
        static void Main(string[] args)

        {
            Console.Write("Введите вашу строку: ");
            string url = Console.ReadLine();

            // Регулярное выражение для проверки URL

            string pattern = @"^https?:\/\/[\w\-\.]+\.[a-z]{2,}(\/\S*)?$";
            //^ — начало строки

            //https ?:// — http:// или https://

            //[\w\-\.] + — доменное имя(буквы, цифры, подчёркивания, точки, дефисы)

            //\.[a-z]{ 2,} — доменная зона: ru, com, org, info

            //(\/\S) ? * — необязательный путь после домена(/ page ? id = 5)

            //$ — конец строки

            bool isValid = Regex.IsMatch(url, pattern);
            //это метод, который проверяет, подходит ли строка под регулярное выражение. Говоря человеческим языком: «Соответствует ли строка шаблону?»

            if (isValid)
                Console.WriteLine("Введённая строка является корректным URL.");
            else
                Console.WriteLine(" Введённая строка НЕ является корректным URL.");
        }
    }
}
