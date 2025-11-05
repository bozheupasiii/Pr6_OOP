using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr6
{


    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введiть розмiр M (цiле > 1): ");
            if (!int.TryParse(Console.ReadLine(), out int M) || M < 2)
            {
                Console.WriteLine("Невiрний розмiр. M має бути цiлим >= 2.");
                return;
            }

            int[,] A = new int[M, M];

            Console.WriteLine("Виберiть спосiб заповнення матрицi:");
            Console.WriteLine("1 - випадково, 2 - вручну, 3 - приклад 1..M*M");
            string mode = Console.ReadLine();

            if (mode == "1")
            {
                FillRandom(A, 1, 99);
            }
            else if (mode == "2")
            {
                Console.WriteLine("Вводьте по рядку значення...");
                for (int i = 0; i < M; i++)
                    for (int j = 0; j < M; j++)
                    {
                        Console.Write($"A[{i},{j}] = ");
                        while (!int.TryParse(Console.ReadLine(), out A[i, j]))
                            Console.Write($"Помилка. Введiть цiле для A[{i},{j}]: ");
                    }
            }
            else
            {
                int v = 1;
                for (int i = 0; i < M; i++)
                    for (int j = 0; j < M; j++)
                        A[i, j] = v++;
            }

            Console.WriteLine("\nПочаткова матриця:");
            PrintMatrix(A); 


            RecursiveSwap(A, M, 0, 0); 

            Console.WriteLine("\nМатриця пiсля рекурсивної перестановки:");
            PrintMatrix(A); 
        }

        static void RecursiveSwap(int[,] A, int M, int i, int j)
        {

            if (j == M)
            {
                i++; 
                j = 0; 
            }

            if (i == M)
            {
                return; 
            }


            if (i < j && (i + j) < (M - 1))
            {
                int ii = M - 1 - i;
                int jj = j;

                int tmp = A[i, j];
                A[i, j] = A[ii, jj];
                A[ii, jj] = tmp;
            }

            RecursiveSwap(A, M, i, j + 1);
        }


        static void FillRandom(int[,] A, int min, int max)
        {
            Random rnd = new Random();
            int M = A.GetLength(0);
            for (int i = 0; i < M; i++)
                for (int j = 0; j < M; j++)
                    A[i, j] = rnd.Next(min, max + 1);
        }

        static void PrintMatrix(int[,] A)
        {
            int M = A.GetLength(0);
            for (int i = 0; i < M; i++)
            {
                for (int j = 0; j < M; j++)
                    Console.Write($"{A[i, j],5}"); 
                Console.WriteLine();
            }
        }
    }
}