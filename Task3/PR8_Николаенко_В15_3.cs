// ПР8, вариант 15, задача 3: массив элементов матрицы, которые делятся на 3 без остатка
//
// шпора по функциям:
// Main - ввод матрицы, отбор чисел и вывод
// GetMultiplesOfThree - собирает в одномерный массив все элементы матрицы, которые делятся на 3
//   1-й проход считает их количество, 2-й заполняет массив нужной длины
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadMatrix - создаёт матрицу rows x cols и заполняет её с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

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

            // отбираю нужные элементы в одномерный массив
            int[] result = GetMultiplesOfThree(matrix);

            // длина 0 - ничего не нашлось
            if (result.Length == 0)
            {
                Console.WriteLine("Элементов, которые делятся на 3, нет.");
                return;
            }

            Console.WriteLine("Делятся на 3: " + string.Join(", ", result));
        }

        static int[] GetMultiplesOfThree(int[,] matrix)
        {
            // сколько подходящих элементов
            int count = 0;

            // сначала считаю, чтобы узнать размер массива
            // foreach проходит все ячейки матрицы
            foreach (int number in matrix)
            {
                // остаток 0 - делится без остатка, 0 тоже подходит
                if (number % 3 == 0)
                {
                    count++;
                }
            }

            // массив ровно под найденные элементы
            int[] result = new int[count];
            // место для следующего элемента
            int index = 0;

            // второй проход - заполняю, порядок по строкам
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    // то же условие, что при подсчёте
                    if (matrix[i, j] % 3 == 0)
                    {
                        result[index] = matrix[i, j];
                        // следующий пойдёт в следующую ячейку
                        index++;
                    }
                }
            }

            return result;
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
