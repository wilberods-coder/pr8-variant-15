using System;

namespace Task5
{
    internal class Program
    {
        static void Main()
        {
            int rowsA = ReadSize("Количество строк A: ");
            int colsA = ReadSize("Количество столбцов A: ");
            int rowsB = ReadSize("Количество строк B: ");
            int colsB = ReadSize("Количество столбцов B: ");

            // должны совпадать и строки, и столбцы
            if (rowsA != rowsB || colsA != colsB)
            {
                Console.WriteLine("Матрицы должны быть одинакового размера.");
                return;
            }

            int[,] a = ReadMatrix(rowsA, colsA, "A");
            int[,] b = ReadMatrix(rowsB, colsB, "B");

            Console.WriteLine("Матрица A:");
            PrintMatrix(a);
            Console.WriteLine("Матрица B:");
            PrintMatrix(b);

            CompareSums(a, b);
        }

        static void CompareSums(int[,] a, int[,] b)
        {
            // long, чтобы большая сумма поместилась
            long sumA = 0;
            long sumB = 0;

            // размеры равны, поэтому i и j общие для A и B
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    sumA += a[i, j];
                    sumB += b[i, j];
                }
            }

            Console.WriteLine($"Сумма A = {sumA}, сумма B = {sumB}");

            if (sumA > sumB)
            {
                Console.WriteLine("Больше матрица A.");
            }
            else if (sumB > sumA)
            {
                Console.WriteLine("Больше матрица B.");
            }
            else
            {
                Console.WriteLine("Суммы равны.");
            }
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
