using System.Text;

namespace Task9_StringBuilderSubstringSearch
{
    internal class Program
    {
        //Задание 9. Работа с классом StringBuilder
        //11. Найти первое вхождение подстроки в StringBuilder.
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder("Humanitity develops the matematics and informatics");

            Console.Write("Введите подстроку для поиска: ");
            string sub = Console.ReadLine();

            int index = IndexOf(sb, sub);
            //индекс первого вхождения подстроки (число)

            //или - 1, если подстрока не найдена
            if (index != -1)
                Console.WriteLine($"Первое вхождение найдено на позиции: {index}");
            else
                Console.WriteLine("Подстрока не найдена.");
        }

        static int IndexOf(StringBuilder sb, string substring)
        {
            //Если подстрока пустая — возвращаем 0
            if (substring.Length == 0)
                return 0;

            //i — это позиция, где может начинаться подстрока.

            //Мы не идём до конца строки, а только туда, где подстрока ещё может поместиться.
            for (int i = 0; i <= sb.Length - substring.Length; i++)
            {
                //предполагаем, что нашли совпадение заранее
                bool match = true;

                for (int j = 0; j < substring.Length; j++)
                {
                    if (sb[i + j] != substring[j])
                    {
                        match = false;
                        break;
                    }
                }
                //sb[i + j] — это:

                // символ из исходного текста(StringBuilder)

                //на позиции i + j, где i — начало возможного совпадения, j — текущий символ подстроки

                //sb[i + j] — символ в StringBuilder

                //substring[j] — символ в подстроке

                //Если хоть один символ не совпал - match = false, выходим.
                if (match)
                    return i;
            }

            return -1; // не найдено
        }
    }
}
