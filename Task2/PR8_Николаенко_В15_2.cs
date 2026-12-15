// ПР8, вариант 15, задача 2: массив, где каждый элемент - разность максимума и минимума соответствующей строки
//
// шпора по функциям:
// Main - ввод матрицы, получение массива разностей и вывод
// GetRowDifferences - для каждой строки считает max - min и складывает в одномерный массив
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadMatrix - создаёт матрицу rows x cols и заполняет её с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task2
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

            // из матрицы получаю одномерный массив
            int[] differences = GetRowDifferences(matrix);
            Console.WriteLine("Разности максимума и минимума строк: " + string.Join(", ", differences));
        }

        static int[] GetRowDifferences(int[,] matrix)
        {
            // одно число на строку, поэтому длина = количеству строк
            int[] differences = new int[matrix.GetLength(0)];

            // иду по строкам
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                // начинаю с первого элемента строки, а не с нуля
                int min = matrix[i, 0];
                int max = matrix[i, 0];

                // с 1, потому что столбец 0 уже взял
                for (int j = 1; j < matrix.GetLength(1); j++)
                {
                    // нашёл меньше - обновляю минимум
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                    }

                    // нашёл больше - обновляю максимум
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                    }
                }

                // i-я строка -> i-й элемент массива
                differences[i] = max - min;
            }

            return differences;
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
