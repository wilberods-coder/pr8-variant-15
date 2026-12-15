// ПР8, вариант 15, задача 5: определить, какая матрица больше по сумме всех элементов
//
// шпора по функциям:
// Main - ввод размеров и двух матриц, проверка размеров, вывод
// CompareSums - считает суммы всех элементов A и B в одном обходе и пишет, какая матрица больше
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadMatrix - создаёт матрицу rows x cols и заполняет её с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task5
{
    internal class Program
    {
        static void Main()
        {
            // размеры ввожу отдельно, чтобы их проверить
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

            // заполняю обе матрицы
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
                    // одна и та же ячейка [i, j] в обеих матрицах
                    sumA += a[i, j];
                    sumB += b[i, j];
                }
            }

            Console.WriteLine($"Сумма A = {sumA}, сумма B = {sumB}");

            // сравниваю суммы, бывает и ничья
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
            // показываю вопрос без перехода на новую строку
            Console.Write(message);
            // сюда TryParse запишет число
            int number;

            // спрашиваю, пока не введут целое число
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                // ввели буквы или пусто - прошу ещё раз
                Console.Write("Нужно целое число: ");
            }

            // число правильное, отдаю его
            return number;
        }

        static int ReadSize(string message)
        {
            // сначала просто читаю число
            int size = ReadNumber(message);

            // размер не может быть нулевым или отрицательным
            while (size <= 0)
            {
                // переспрашиваю, пока не будет больше нуля
                size = ReadNumber("Размер должен быть больше нуля: ");
            }

            return size;
        }

        static int[,] ReadMatrix(int rows, int cols, string name)
        {
            // пустая матрица нужного размера
            int[,] matrix = new int[rows, cols];

            // i - номер строки
            for (int i = 0; i < rows; i++)
            {
                // j - номер столбца
                for (int j = 0; j < cols; j++)
                {
                    // в подсказке показываю, какую ячейку вводят
                    matrix[i, j] = ReadNumber($"{name}[{i}, {j}] = ");
                }
            }

            return matrix;
        }

        static void PrintMatrix(int[,] matrix)
        {
            // GetLength(0) - сколько строк
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                // GetLength(1) - сколько столбцов
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // 6 - ширина столбца, чтобы было ровно
                    Console.Write($"{matrix[i, j],6}");
                }

                // строка закончилась - переход на новую
                Console.WriteLine();
            }
        }
    }
}
