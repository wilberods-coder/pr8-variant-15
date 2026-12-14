using System;

namespace Task1
{
    internal class Program
    {
        static void Main()
        {
            int count = ReadSize("Размер массива N: ");
            int[] array = ReadArray(count, "a");

            Console.WriteLine("Исходный массив: " + string.Join(", ", array));

            // (int) отбрасывает дробную часть корня
            int size = (int)Math.Sqrt(array.Length);
            int[] sorted = GetSortedPart(array, size * size);

            Console.WriteLine($"K = {size}, использую первых элементов: {sorted.Length}");
            Console.WriteLine("По убыванию: " + string.Join(", ", sorted));

            Console.WriteLine("Змейка по строкам из правого нижнего угла:");
            PrintMatrix(FillSnake(sorted, size));
        }

        static int[] GetSortedPart(int[] array, int length)
        {
            // копия, чтобы не менять исходный массив
            int[] part = new int[length];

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
            int[,] matrix = new int[size, size];
            // номер элемента в одномерном массиве
            int index = 0;

            // строки снизу вверх
            for (int i = size - 1; i >= 0; i--)
            {
                // сколько строк уже пройдено: чётное - влево, нечётное - вправо
                if ((size - 1 - i) % 2 == 0)
                {
                    for (int j = size - 1; j >= 0; j--)
                    {
                        matrix[i, j] = values[index++];
                    }
                }
                else
                {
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

        static int[] ReadArray(int size, string name)
        {
            int[] array = new int[size];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = ReadNumber($"{name}[{i}] = ");
            }

            return array;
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
