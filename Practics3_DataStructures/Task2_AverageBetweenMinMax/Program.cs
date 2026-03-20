using System;

namespace Task2_AverageBetweenMinMax
{
    internal class Program
    {
        //Во всех задачах сформировать и вывести на экран одномерный массив
        //согласно варианту. Произвести его сортировку и бинарный поиск числа k (k -
        //вводится с клавиатуры). Напишите программу для решения задачи:

        //11. Пусть дана последовательность из 100 различных целых чисел.
        //Найдите среднее арифметическое чисел этой последовательности,
        //расположенных между максимальным и минимальным числами
        //(в сумму включить и оба этих числа).

        static void Main(string[] args)
        {
            // Создаём массив из 100 случайных чисел
            int[] arr = new int[100];
            Random rnd = new Random();

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rnd.Next(-100, 100);
            }

            Console.WriteLine("Исходный массив:");
            PrintArray(arr);

            // Сортировка массива
            Array.Sort(arr);

            Console.WriteLine("\nОтсортированный массив:");
            PrintArray(arr);

            // Ввод числа k для бинарного поиска
            Console.Write("\nВведите число k для бинарного поиска: ");
            int k = Convert.ToInt32(Console.ReadLine());

            // Бинарный поиск
            int pos = BinarySearch(arr, k);

            if (pos != -1)
                Console.WriteLine($"Число {k} найдено в отсортированном массиве на позиции {pos}");
            else
                Console.WriteLine($"Число {k} не найдено в массиве.");

            // Находим индексы минимального и максимального элементов
            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 1; i < arr.Length; i++)
            {
                // сравниваем значения, а не индексы
                if (arr[i] < arr[minIndex])
                    minIndex = i;

                if (arr[i] > arr[maxIndex])
                    maxIndex = i;
            }

            // Определяем направление (min может быть после max)
            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);

            // Считаем сумму и количество элементов между ними (включая оба)
            int sum = 0;
            int count = 0;

            for (int j = start; j <= end; j++) // <= чтобы включить оба
            {
                sum += arr[j];
                count++;
            }

            // Среднее арифметическое
            double avg = (double)sum / count;

            Console.WriteLine($"\nМинимальный элемент: {arr[minIndex]} (индекс {minIndex})");
            Console.WriteLine($"Максимальный элемент: {arr[maxIndex]} (индекс {maxIndex})");
            Console.WriteLine($"Количество элементов между ними (включая оба): {count}");
            Console.WriteLine($"Среднее арифметическое: {avg:F2}");
        }

        // Метод для вывода массива
        static void PrintArray(int[] arr)
        {
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine();
        }

        // Классический бинарный поиск
        static int BinarySearch(int[] arr, int k)
        {
            // Левая граница диапазона поиска (начало массива)
            int left = 0;

            // Правая граница диапазона поиска (конец массива)
            int right = arr.Length - 1;

            // Пока диапазон не сузился до невозможного (левая граница не пересекла правую)
            while (left <= right)
            {
                // Находим середину текущего диапазона
                // Деление на 2 — быстрый способ найти середину
                int mid = (left + right) / 2;

                // Если элемент в середине равен искомому — возвращаем его индекс
                if (arr[mid] == k)
                    return mid;

                // Если элемент в середине меньше искомого —
                // значит искомый элемент может быть только справа
                if (arr[mid] < k)
                    left = mid + 1;   // сдвигаем левую границу вправо
                else
                    // Иначе элемент в середине больше искомого —
                    // значит искомый элемент может быть только слева
                    right = mid - 1;  // сдвигаем правую границу влево
            }

            // Если цикл завершился — элемент не найден
            return -1;
        }
    }
}

