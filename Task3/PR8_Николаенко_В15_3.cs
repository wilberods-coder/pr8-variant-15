using System;

namespace Task3
{
    internal class Program
    {
        static void Main()
        {
            int rows = ReadSize("Количество строк: ");
            int cols = ReadSize("Количество столбцов: ");
            int[,] matrix = ReadMatrix(rows, cols, "a");

            Console.WriteLine("Исходная матрица:");
            PrintMatrix(matrix);

            int[] result = GetMultiplesOfThree(matrix);

            if (result.Length == 0)
            {
                Console.WriteLine("Элементов, которые делятся на 3, нет.");
                return;
            }

            Console.WriteLine("Делятся на 3: " + string.Join(", ", result));
        }

        static int[] GetMultiplesOfThree(int[,] matrix)
        {
            int count = 0;

            // сначала считаю, чтобы узнать размер массива
            foreach (int number in matrix)
            {
                // 0 тоже делится на 3
                if (number % 3 == 0)
                {
                    count++;
                }
            }

            int[] result = new int[count];
            // место для следующего элемента
            int index = 0;

            // второй проход - заполняю, порядок по строкам
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] % 3 == 0)
                    {
                        result[index] = matrix[i, j];
                        index++;
                    }
                }
            }

            return result;
        }

        static int ReadNumber(string message)
        {
            Console.Write(message);
            int number;

            // спрашиваю, пока не введут целое число
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Нужно целое число: ");
            }

            return number;
        }

        static int ReadSize(string message)
        {
            int size = ReadNumber(message);

            // размер не может быть нулевым или отрицательным
            while (size <= 0)
            {
                size = ReadNumber("Размер должен быть больше нуля: ");
            }

            return size;
        }

        static int[,] ReadMatrix(int rows, int cols, string name)
        {
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = ReadNumber($"{name}[{i}, {j}] = ");
                }
            }

            return matrix;
        }

        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // 6 - ширина столбца, чтобы было ровно
                    Console.Write($"{matrix[i, j],6}");
                }

                Console.WriteLine();
            }
        }
    }
}
