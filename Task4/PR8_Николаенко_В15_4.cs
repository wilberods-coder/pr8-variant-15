// ПР8, вариант 15, задача 4: определить, какой массив больше по сумме элементов
//
// шпора по функциям:
// Main - ввод длин и двух массивов, проверка длин, вывод
// CompareSums - считает суммы A и B в одном цикле и пишет, какой массив больше
// ReadNumber - выводит вопрос и читает целое число, пока не введут правильно
// ReadSize - то же самое, но число должно быть больше нуля (для размеров)
// ReadArray - создаёт одномерный массив и заполняет его с клавиатуры

using System;

namespace Task4
{
    internal class Program
    {
        static void Main()
        {
            // длины ввожу отдельно, чтобы их проверить
            int sizeA = ReadSize("Размер массива A: ");
            int sizeB = ReadSize("Размер массива B: ");

            // по условию длины одинаковые
            if (sizeA != sizeB)
            {
                Console.WriteLine("Массивы должны быть одинаковой длины.");
                return;
            }

            // заполняю оба массива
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
                // один и тот же индекс i в обоих массивах
                sumA += a[i];
                sumB += b[i];
            }

            Console.WriteLine($"Сумма A = {sumA}, сумма B = {sumB}");

            // сравниваю суммы, бывает и ничья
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
    }
}
