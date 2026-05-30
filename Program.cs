using System;

namespace _1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("   ЛАБОРАТОРНАЯ РАБОТА №1: РАБОТА С МАССИВАМИ     ");
                Console.WriteLine("==================================================");
                Console.WriteLine("Введите номер варианта (от 1 до 14).");
                Console.WriteLine("Для завершения программы введите 0.");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int variant)) continue;
                if (variant == 0) break;

                Console.Clear();
                Random random = new Random();

                switch (variant)
                {
                    case 1:
                        int[] b1 = new int[15];
                        int kolpol1 = 0;
                        int sumnechet1 = 0;
                        Console.WriteLine("Исходный массив B[15]:");
                        for (int i = 0; i < b1.Length; i++)
                        {
                            b1[i] = random.Next(-10, 11);
                            Console.Write(b1[i] + " ");
                            if (b1[i] > 0) kolpol1++;
                            if (b1[i] % 2 != 0) sumnechet1 += b1[i];
                        }
                        Console.WriteLine("\n\nРезультаты:");
                        Console.WriteLine("Количество положительных: " + kolpol1);
                        Console.WriteLine("Сумма нечетных элементов: " + sumnechet1);
                        break;

                    case 2:
                        int[] a2 = new int[10];
                        int sumpol2 = 0;
                        int kolchet2 = 0;
                        Console.WriteLine("Исходный массив A[10]:");
                        for (int i = 0; i < a2.Length; i++)
                        {
                            a2[i] = random.Next(-10, 11);
                            Console.Write(a2[i] + " ");
                            if (a2[i] > 0) sumpol2 += a2[i];
                            if (a2[i] % 2 == 0) kolchet2++;
                        }
                        Console.WriteLine("\n\nРезультаты:");
                        Console.WriteLine("Сумма положительных: " + sumpol2);
                        Console.WriteLine("Количество четных элементов: " + kolchet2);
                        break;

                    case 3:
                        int[] t3 = new int[15];
                        int sum3 = 0;
                        int k3 = 0;
                        Console.WriteLine("Исходный массив T[15]:");
                        for (int i = 0; i < t3.Length; i++)
                        {
                            t3[i] = random.Next(0, 21);
                            Console.Write(t3[i] + " ");
                            if (t3[i] >= 5 && t3[i] <= 15)
                            {
                                sum3 += t3[i];
                                k3++;
                            }
                        }
                        Console.WriteLine("\n\nРезультат:");
                        if (k3 > 0) Console.WriteLine("Среднее арифметическое: " + (double)sum3 / k3);
                        else Console.WriteLine("Элементов в заданном диапазоне нет.");
                        break;

                    case 4:
                        int[] c4 = new int[10];
                        double prozv4 = 1.0;
                        int k4 = 0;
                        int sum4 = 0;
                        Console.WriteLine("Исходный массив C[10]:");
                        for (int i = 0; i < c4.Length; i++)
                        {
                            c4[i] = random.Next(1, 11);
                            Console.Write(c4[i] + " ");
                            if (c4[i] % 2 == 0) { prozv4 *= c4[i]; k4++; }
                            else sum4 += c4[i];
                        }
                        Console.WriteLine("\n\nРезультат:");
                        if (k4 > 0) Console.WriteLine("Среднее геометрическое четных: " + Math.Pow(prozv4, 1.0 / k4));
                        else Console.WriteLine("Четных элементов нет.");
                        Console.WriteLine("Сумма нечетных: " + sum4);
                        break;

                    case 5:
                        int[] b5 = new int[16];
                        int k5 = 0;
                        Console.Write("Введите пороговое число 'a': ");
                        int a5 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Исходный массив B[16]:");
                        for (int i = 0; i < b5.Length; i++)
                        {
                            b5[i] = random.Next(1, 41);
                            Console.Write(b5[i] + " ");
                            if (b5[i] % 4 == 0 && b5[i] <= a5) k5++;
                        }
                        Console.WriteLine("\n\nРезультат:");
                        Console.WriteLine("Количество элементов, кратных 4 и <= " + a5 + ": " + k5);
                        break;

                    case 6:
                        double[] a6 = new double[5];
                        double sum6 = 0;
                        Console.WriteLine("Исходный массив из 5 элементов:");
                        for (int i = 0; i < a6.Length; i++)
                        {
                            a6[i] = random.Next(1, 21);
                            Console.Write(a6[i] + " ");
                            sum6 += a6[i];
                        }
                        Console.WriteLine("\n\nСумма элементов: " + sum6);
                        Console.WriteLine("Преобразованный массив:");
                        for (int i = 0; i < a6.Length; i++) Console.Write((a6[i] / sum6).ToString("F4") + " ");
                        Console.WriteLine();
                        break;

                    case 7:
                        double[] a7 = new double[6];
                        double sum7 = 0;
                        Console.WriteLine("Исходный массив из 6 элементов:");
                        for (int i = 0; i < a7.Length; i++)
                        {
                            a7[i] = random.Next(1, 31);
                            Console.Write(a7[i] + " ");
                            sum7 += a7[i];
                        }
                        double avg7 = sum7 / a7.Length;
                        Console.WriteLine("\n\nСреднее значение: " + avg7);
                        Console.WriteLine("Преобразованный массив:");
                        for (int i = 0; i < a7.Length; i++) Console.Write((a7[i] - avg7).ToString("F2") + " ");
                        Console.WriteLine();
                        break;

                    case 8:
                        int[] a8 = new int[20];
                        int kotr8 = 0;
                        int kpol8 = 0;
                        Console.WriteLine("Исходный массив [20]:");
                        for (int i = 0; i < a8.Length; i++)
                        {
                            a8[i] = random.Next(-15, 16);
                            Console.Write(a8[i] + " ");
                            if (a8[i] < 0) kotr8++;
                            else if (a8[i] > 0) kpol8++;
                        }
                        Console.WriteLine("\n\nРезультаты:");
                        Console.WriteLine("Количество отрицательных: " + kotr8);
                        Console.WriteLine("Количество положительных: " + kpol8);
                        break;

                    case 9:
                        int[] a9 = new int[10];
                        double sum9 = 0;
                        Console.WriteLine("Исходный массив [10]:");
                        for (int i = 0; i < a9.Length; i++)
                        {
                            a9[i] = random.Next(1, 50);
                            Console.Write(a9[i] + " ");
                            sum9 += a9[i];
                        }
                        double avg9 = sum9 / a9.Length;
                        double minDiff = double.MaxValue;
                        int idx = 0;
                        for (int i = 0; i < a9.Length; i++)
                        {
                            if (Math.Abs(a9[i] - avg9) < minDiff)
                            {
                                minDiff = Math.Abs(a9[i] - avg9);
                                idx = i;
                            }
                        }
                        Console.WriteLine("\n\nСреднее значение: " + avg9);
                        Console.WriteLine("Ближайший элемент: " + a9[idx]);
                        Console.WriteLine("Индекс элемента: " + idx);
                        break;

                    case 10:
                        int[] a10 = new int[10];
                        int s10 = 0;
                        Console.WriteLine("Исходный массив [10]:");
                        for (int i = 0; i < a10.Length; i++)
                        {
                            a10[i] = random.Next(0, 5);
                            Console.Write(a10[i] + " ");
                            s10 += a10[i];
                        }
                        Console.WriteLine("\n\nСумма элементов: " + s10);
                        if (s10 > 10)
                        {
                            int k = 0;
                            for (int i = 0; i < 10; i++) if (a10[i] % 2 == 0) k++;
                            Console.WriteLine("Количество четных элементов: " + k);
                        }
                        else
                        {
                            long p = 1;
                            for (int i = 0; i < 10; i++) if (a10[i] % 2 != 0) p *= a10[i];
                            Console.WriteLine("Произведение нечетных элементов: " + p);
                        }
                        break;

                    case 11:
                        int[] a11 = new int[10];
                        long p11 = 1;
                        Console.WriteLine("Исходный массив [10]:");
                        for (int i = 0; i < a11.Length; i++)
                        {
                            a11[i] = random.Next(-2, 5);
                            Console.Write(a11[i] + " ");
                            p11 *= a11[i];
                        }
                        Console.WriteLine("\n\nПроизведение элементов: " + p11);
                        if (p11 > 100)
                        {
                            int s = 0;
                            for (int i = 0; i < 10; i++) if (a11[i] > 0) s += a11[i];
                            Console.WriteLine("Сумма положительных элементов: " + s);
                        }
                        else
                        {
                            int k = 0;
                            for (int i = 0; i < 10; i++) if (a11[i] < 0) k++;
                            Console.WriteLine("Количество отрицательных элементов: " + k);
                        }
                        break;

                    case 12:
                        int[] a12 = new int[10];
                        long p12 = 1;
                        Console.WriteLine("Исходный массив [10]:");
                        for (int i = 0; i < a12.Length; i++)
                        {
                            a12[i] = random.Next(-2, 6);
                            Console.Write(a12[i] + " ");
                            p12 *= a12[i];
                        }
                        Console.WriteLine("\n\nПроизведение элементов: " + p12);
                        if (p12 > 200)
                        {
                            long p = 1;
                            for (int i = 0; i < 10; i++) if (a12[i] > 0) p *= a12[i];
                            Console.WriteLine("Произведение положительных элементов: " + p);
                        }
                        else
                        {
                            int k = 0;
                            for (int i = 0; i < 10; i++) if (a12[i] < 0) k++;
                            Console.WriteLine("Количество отрицательных элементов: " + k);
                        }
                        break;

                    case 13:
                        int[,] a13 = new int[10, 10];
                        Console.Write("Введите n (0-18): ");
                        int n = int.Parse(Console.ReadLine());
                        int sum13 = 0;
                        Console.WriteLine("\nИсходная матрица [10x10]:");
                        for (int i = 0; i < 10; i++)
                        {
                            for (int j = 0; j < 10; j++)
                            {
                                a13[i, j] = random.Next(1, 10);
                                Console.Write(a13[i, j] + "\t");
                                if (i + j == n) sum13 += a13[i, j];
                            }
                            Console.WriteLine();
                        }
                        Console.WriteLine("\nСумма элементов (i + j = n): " + sum13);
                        break;

                    case 14:
                        int[,] a14 = new int[5, 5];
                        Console.WriteLine("Исходная матрица [5x5]:");
                        for (int i = 0; i < 5; i++)
                        {
                            for (int j = 0; j < 5; j++)
                            {
                                a14[i, j] = random.Next(10, 100);
                                Console.Write(a14[i, j] + "\t");
                            }
                            Console.WriteLine();
                        }
                        Console.WriteLine("\nМинимальные в строках:");
                        for (int i = 0; i < 5; i++)
                        {
                            int min = a14[i, 0];
                            for (int j = 1; j < 5; j++) if (a14[i, j] < min) min = a14[i, j];
                            Console.Write(min + " ");
                        }
                        Console.WriteLine("\n\nМаксимальные в столбцах:");
                        for (int j = 0; j < 5; j++)
                        {
                            int max = a14[0, j];
                            for (int i = 1; i < 5; i++) if (a14[i, j] > max) max = a14[i, j];
                            Console.Write(max + " ");
                        }
                        Console.WriteLine();
                        break;
                }
                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey();
            }
        }
    }
}