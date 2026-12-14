using System;

namespace Task4
{
    internal class Program
    {
        static void Main()
        {
            int sizeA = ReadSize("Размер массива A: ");
            int sizeB = ReadSize("Размер массива B: ");

            // по условию длины одинаковые
            if (sizeA != sizeB)
            {
                Console.WriteLine("Массивы должны быть одинаковой длины.");
                return;
            }

            int[] a = ReadArray(sizeA, "A");
            int[] b = ReadArray(sizeB, "B");

            Console.WriteLine("Массив A: " + string.Join(", ", a));
            Console.WriteLine("Массив B: " + string.Join(", ", b));

            CompareSums(a, b);
        }

        static void CompareSums(int[] a, int[] b)
        {
            // long, чтобы большая сумма поместилась
            long sumA = 0;
            long sumB = 0;

            // длины равны, поэтому хватает одного цикла
            for (int i = 0; i < a.Length; i++)
            {
                sumA += a[i];
                sumB += b[i];
            }

            Console.WriteLine($"Сумма A = {sumA}, сумма B = {sumB}");

            if (sumA > sumB)
            {
                Console.WriteLine("Больше массив A.");
            }
            else if (sumB > sumA)
            {
                Console.WriteLine("Больше массив B.");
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

        static int[] ReadArray(int size, string name)
        {
            int[] array = new int[size];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = ReadNumber($"{name}[{i}] = ");
            }

            return array;
        }
    }
}
