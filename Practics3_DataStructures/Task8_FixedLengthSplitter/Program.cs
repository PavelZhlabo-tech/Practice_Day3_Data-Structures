using System;

namespace Task8_FixedLengthSplitter
{
    internal class Program
    {
        //Задание 8. Работа со строками
        //11. Разбить строку на несколько строк фиксированной длины
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            string text = Console.ReadLine();

            Console.Write("Введите фиксированную длину строки");
            
            int length = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Результат:");

            for(int i = 0; i < text.Length; i += length)
            {
                // Если оставшаяся часть строки короче length — берём только остаток
                int chunkSize = Math.Min(length, text.Length - i);

                // length — это желаемая длина куска
                //Например, ты хочешь разбивать строку по 5 символов.

                // text.Length - i — сколько символов осталось до конца строки
                //Если строка заканчивается, остаток может быть меньше, чем length.

                //Math.Min(a, b) выбирает МЕНЬШЕЕ из двух чисел
                //То есть:

                //если осталось много символов берём length

                //если осталось мало символов берём только остаток

                // length — это желаемая длина куска
                //Например, ты хочешь разбивать строку по 5 символов.

                // text.Length - i — сколько символов осталось до конца строки
                //Если строка заканчивается, остаток может быть меньше, чем length.

                //Math.Min(a, b) выбирает МЕНЬШЕЕ из двух чисел
                //То есть:

                //если осталось много символов берём length

                //если осталось мало символов берём только остаток
                //и выводим этот остаток
                string part = text.Substring(i, chunkSize);
                Console.WriteLine(part);
            }
        }
    }
}
