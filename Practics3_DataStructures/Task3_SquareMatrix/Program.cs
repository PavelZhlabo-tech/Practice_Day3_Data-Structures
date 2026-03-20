using System;

namespace Task3_SquareMatrix
{
    internal class Program
    {
        //Задание 3.
        //В каждой задаче задается квадратная целочисленная матрица NxN(значение
        //N вводится с клавиатуры, N<10). Программа должна заполнять матрицу
        //случайными числами из диапазона[a, b] (a, b вводятся с клавиатуры) и
        //осуществлять вывод на экран исходной матрицы.
        //
        //Затем необходимо
        //произвести необходимые действия и напечатать результаты.

        //11 Вычислить сумму чисел, принадлежащих промежутку[K, L).
        //Определить наибольший элемент k - того столбца(значение k вводится с
        //клавиатуры).
        static void Main(string[] args)
        {
            //Console.Write("Введите N (N < 10): ");
            //int N = int.Parse(Console.ReadLine());

            Console.Write("Введите N (N < 10): ");
            int N = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите a(нижняя граница диапозона: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите b(верхняя граница диапозона: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int[,] Matrix1 = new int[N, N];

            Random rnd = new Random();

            //заполняем матрицу
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    Matrix1[i, j] = rnd.Next(a, b + 1);      //Метод Random.Next(min, max) работает так:  min — включительно max — НЕ включительно То есть он генерирует числа в диапазоне:  [a,max-1]
                    
                    Console.WriteLine(Matrix1[i,j]);
                }
            }

            Console.Write("Введите K (нижняя граница интервала): ");
            int K = int.Parse(Console.ReadLine());

            Console.Write("Введите L (верхняя граница интервала): ");
            int L = int.Parse(Console.ReadLine());

            

            // Вывод матрицы
            Console.WriteLine("Исходная матрица:");
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    Console.Write(Matrix1[i, j] + "\t");
                }
                Console.WriteLine();
            }


            // 1. Сумма чисел в интервале [K, L)
            int sum = 0;

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    if (Matrix1[i, j] >= K && Matrix1[i, j] < L)
                        sum += Matrix1[i, j];
                }
            }

            Console.Write("Введите номер столбца k: ");
            int k = int.Parse(Console.ReadLine());

            // 2. Максимум в k‑том столбце
            //int maxInColumn = Matrix1[0, k];

            //for (int i = 1; i < N; i++)
            //{
            //    if (Matrix1[i, k] > maxInColumn)
            //        maxInColumn = Matrix1[i, k];
            //}

            int maxInColumn = Matrix1[0, k];  //Это как сказать: «Пока что считаю, что самый большой элемент — это тот, что стоит в первой строке столбца k».

            //Почему так?
            //потому что нам нужен какой‑то начальный максимум

            //логично взять первый элемент столбца

            for (int i = 1; i < N; i++)
            {
                if (Matrix1[i, k] > maxInColumn)
                    //3.Сравниваем каждый элемент столбца с текущим максимумом

                    //if (Matrix1[i, k] > maxInColumn)
                    //                    Это значит:

                    //«Если элемент в строке i, столбце k больше, чем текущий максимум — обновляем максимум».

                    //4.Обновляем максимум, если нашли большее число

                    //maxInColumn = Matrix1[i, k];
                    //То есть:

                    //«Теперь этот элемент — новый самый большой».
                    maxInColumn = Matrix1[i, k];
            }

            Console.WriteLine($"\nСумма чисел в интервале [{K}, {L}): {sum}");
            Console.WriteLine($"Наибольший элемент в столбце {k}: {maxInColumn}");
        }
    }
}
