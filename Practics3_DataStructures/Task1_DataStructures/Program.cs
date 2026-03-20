using System;

namespace Task1_PositiveElementsInMassive
{
    internal class Program
    {
        //Задания по теме: «Структуры данных.Алгоритмы обработки структур
        //данных»
        //Задание 1.
        //11. Вывести на экран дисплея положительные элементы массива и найти
        //их количество.
        static void Main(string[] args)
        {

            int[] arr = { -18, 8, 10, 22, -5, -12, 14, 150 }; //создаём массив

            int count = 0;

            Console.WriteLine("Положительные элементы массива:");
            
            for(int i=0; i<arr.Length; i++)
            {
                if (arr[i] > 0)
                {
                    Console.WriteLine(arr[i]);
                    count++;

                }
            }

            Console.WriteLine();
            Console.WriteLine("Количество положительных элементов: " + count);

        }
    }
}
