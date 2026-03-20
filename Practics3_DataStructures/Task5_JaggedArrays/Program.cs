using System;

namespace Task5_JaggedArrays
{
    internal class Program
    {
        //Задание 5. Работа со ступенчатыми массивами
        //11. Найти строку, сумма чисел которой является простым числом.
       
            static void Main(string[] args)
            {
                // Создаём ступенчатый массив
                int[][] arr = new int[][]
                {
                    new int[] { 1, 2, 3, 4 },
                    new int[] { 10, 5, 2 },
                    new int[] { 7, 11 },
                    new int[] { 4, 4, 4, 4, 4 }
                };

                Console.WriteLine("Ступенчатый массив:");
                for (int i = 0; i < arr.Length; i++)
                {
                    Console.Write("Строка " + i + ": ");
                    foreach (int x in arr[i])
                        Console.Write(x + " ");
                    Console.WriteLine();
                }

                Console.WriteLine();

                // Ищем строку, сумма которой — простое число
                for (int i = 0; i < arr.Length; i++)
                {
                    int sum = 0;

                    for (int j = 0; j < arr[i].Length; j++)
                    {
                        sum += arr[i][j];

                    }

                    if (IsPrime(sum))
                    {
                        Console.WriteLine($"Строка {i} имеет простую сумму = {sum}");
                    }
                }
            }

            // Проверка на простое число
            static bool IsPrime(int n)
            {
                if (n < 2) return false;

                for (int i = 2; i * i <= n; i++)
                    if (n % i == 0)
                        return false;

                return true;
            }
    }
}

