// ПР8, вариант 15, задача 1: первые K² элементов отсортировать по убыванию и заполнить матрицу K x K горизонтальной змейкой из правого нижнего угла
//
// шпора по функциям:
// Main - ввод массива, вычисление K, сортировка, змейка и вывод
// GetSortedPart - копирует первые length элементов и сортирует копию по убыванию
// FillSnake - раскладывает отсортированный массив в матрицу K x K змейкой по строкам из правого нижнего угла
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadArray - создаёт одномерный массив и заполняет его с клавиатуры
// PrintMatrix - выводит матрицу на экран ровными столбцами

using System;

namespace Task1
{
    internal class Program
    {
        static void Main()
        {
            // N - сколько чисел будет в массиве
            int count = ReadSize("Размер массива N: ");
            int[] array = ReadArray(count, "a");

            // Join склеивает элементы через запятую
            Console.WriteLine("Исходный массив: " + string.Join(", ", array));

            // (int) отбрасывает дробную часть корня
            int size = (int)Math.Sqrt(array.Length);
            // в матрицу K x K влезает ровно K² элементов
            int[] sorted = GetSortedPart(array, size * size);

            Console.WriteLine($"K = {size}, использую первых элементов: {sorted.Length}");
            Console.WriteLine("По убыванию: " + string.Join(", ", sorted));

            Console.WriteLine("Змейка по строкам из правого нижнего угла:");
            // сразу строю матрицу и вывожу
            PrintMatrix(FillSnake(sorted, size));
        }

        static int[] GetSortedPart(int[] array, int length)
        {
            // копия, чтобы не менять исходный массив
            int[] part = new int[length];

            // беру только первые length элементов
            for (int i = 0; i < length; i++)
            {
                part[i] = array[i];
            }

            // Sort сортирует по возрастанию, Reverse переворачивает
            Array.Sort(part);
            Array.Reverse(part);

            return part;
        }

        static int[,] FillSnake(int[] values, int size)
        {
            // пустая матрица K x K
            int[,] matrix = new int[size, size];
            // номер элемента в одномерном массиве
            int index = 0;

            // строки снизу вверх
            for (int i = size - 1; i >= 0; i--)
            {
                // сколько строк уже пройдено: чётное - влево, нечётное - вправо
                if ((size - 1 - i) % 2 == 0)
                {
                    // справа налево
                    for (int j = size - 1; j >= 0; j--)
                    {
                        // беру следующий элемент и сдвигаю index
                        matrix[i, j] = values[index++];
                    }
                }
                else
                {
                    // слева направо
                    for (int j = 0; j < size; j++)
                    {
                        matrix[i, j] = values[index++];
                    }
                }
            }

            return matrix;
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

        static int[] ReadArray(int size, string name)
        {
            // пустой массив нужной длины
            int[] array = new int[size];

            // индексы от 0 до Length - 1
            for (int i = 0; i < array.Length; i++)
            {
                // в подсказке показываю номер элемента
                array[i] = ReadNumber($"{name}[{i}] = ");
            }

            return array;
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
