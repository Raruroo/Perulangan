using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char ulang;

            do
            {
                Console.Clear();
                Console.WriteLine("Pilih program yang akan dijalankan");
                Console.WriteLine("1. Deret bilangan Fibonacci");
                Console.WriteLine("2. Segitiga Pascal");
                Console.Write("Masukkan pilihan anda: ");
                int pilihan = int.Parse(Console.ReadLine());

                Console.WriteLine();

                switch (pilihan)
                {
                    case 1:
                        Console.WriteLine("Anda memilih Deret bilangan Fibonacci");
                        Console.Write("Masukkan jumlah data yang akan ditampilkan: ");
                        int jumlah = int.Parse(Console.ReadLine());
                        TampilkanFibonacci(jumlah);
                        break;

                    case 2:
                        Console.WriteLine("Anda memilih Segitiga Pascal");
                        Console.Write("Masukkan jumlah baris segitiga: ");
                        int baris = int.Parse(Console.ReadLine());
                        TampilkanSegitigaPascal(baris);
                        break;

                    default:
                        Console.WriteLine("Pilihan tidak valid!");
                        break;
                }

                Console.WriteLine();
                Console.Write("Apakah anda ingin mengulang program (Y/N): ");
                ulang = char.ToLower(Console.ReadKey().KeyChar);
                Console.WriteLine();

            } while (ulang == 'y');
        }

        static void TampilkanFibonacci(int n)
        {
            int a = 1, b = 1, c;
            Console.Write("Deret Fibonacci: ");

            for (int i = 1; i <= n; i++)
            {
                Console.Write(a);
                if (i < n)
                    Console.Write(", ");

                c = a + b;
                a = b;
                b = c;
            }

            Console.WriteLine();
        }

        static void TampilkanSegitigaPascal(int baris)
        {
            for (int i = 0; i < baris; i++)
            {
                // Spasi di awal biar berbentuk segitiga
                for (int j = baris - i; j > 0; j--)
                    Console.Write(" ");

                int nilai = 1;
                for (int k = 0; k <= i; k++)
                {
                    Console.Write($"{nilai} ");
                    nilai = nilai * (i - k) / (k + 1);
                }
                Console.WriteLine();
            }
        }
    }
}
