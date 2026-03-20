using System;
using System.Collections.Generic;

namespace Task6_WorkingWithSymbols
{
    internal class Program
    {
        //Задание 6. Работа с символами
        //11. Найти подстроку максимальной длины, состоящую только из
        //уникальных символов.
        static void Main(string[] args)
        {
            Console.Write("Введите вашу строку: ");
            string Usersstr = Console.ReadLine();

            string result = LongestUniqueSubstring(Usersstr);

            Console.WriteLine($"Самая длинная подстрока из уникальных символов: {result}");
            Console.WriteLine($"Её длина: {result.Length}");
        }
        static string LongestUniqueSubstring(string s)
        {
            HashSet<char> set = new HashSet<char>();
            //HashSet — это коллекция, которая хранит только уникальные элементы.
            //В нашем случае — уникальные символы.
            int left = 0; //Это левая граница окна. «С какого индекса начинается текущая уникальная подстрока». 
            //Когда встречается повтор символа — left двигается вправо.

            int maxLen = 0;
            int startIndex = 0;

            for (int right = 0; right < s.Length; right++)
            {
                // Если символ повторяется — сдвигаем левую границу
                while (set.Contains(s[right]))
                {
                    set.Remove(s[left]);
                    left++;
                }

                // Добавляем новый символ
                set.Add(s[right]);

                // Проверяем, стало ли окно больше
                if (right - left + 1 > maxLen)
                {
                    maxLen = right - left + 1;
                    startIndex = left;
                }
            }

            return s.Substring(startIndex, maxLen);
        }
    }
}
