using System;

namespace Task7_TheSearchOfSubstr
{
    internal class Program
    {
        //Задание 7. Работа со строками
        //11. Определить, содержит ли строка подстроку с определенным словом.
        static void Main(string[] args)
        {
            Console.Write("Введите вашу строку: ");
            string text = Console.ReadLine();

            Console.Write("Введите слово(подстроку) для поиска: ");
            string SearchingWord = Console.ReadLine();

            // Проверяем, содержит ли строка подстроку, которую вы ввели для поиска
            if (text.Contains(SearchingWord))
            {
                Console.WriteLine("Строка содержит указанное слово(подстроку).");
            }
            else
            {
                Console.WriteLine("Строка НЕ содержит указанное слово.");
            }
        }
    }
}
