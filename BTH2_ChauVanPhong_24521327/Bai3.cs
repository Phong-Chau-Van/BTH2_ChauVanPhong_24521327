using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace BTH2_ChauVanPhong_24521327
{
    public class Bai3
    {
        static int Nhap()
        {
            int n;
            while (true)
            {
                string s = Console.ReadLine();
                if (int.TryParse(s, out n) && n > 0)
                    break;
                Console.WriteLine("Vui long nhap so nguyen duong!");
            }
            return n;
        }

        static void inputArray(int[,] a, int n, int m)
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap hang " + (i + 1) + ": ");
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = Nhap();
                }
            }
        }

        static void outputArray(int[,]a, int n, int m)
        {
            for (int i = 0;i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + " ");
                Console.Write("\n");
            }
        }

        static void findEle(int[,] a, int n, int m, int k)
        {
            int result = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    if (a[i, j] == k)
                    {
                        result = 1;
                        Console.WriteLine("Vi tri cua phan tu: [{0},{1}]", i, j);
                        break;
                    }
            }
            if (result == 0)
                Console.WriteLine("Phan tu khong co trong mang!");
        }

        static bool isPrime(int n)
        {
            if (n < 2)
                return false;

            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        static void findPrime(int[,] a, int n, int m)
        {
            Console.WriteLine("Cac so nguyen to cua ma tran: ");
            bool result = false;
            for (int i = 0;i < n; i++)
                for (int j = 0; j < m; j++)
                    if (isPrime(a[i, j]))
                    {
                        result = true;
                        Console.Write(a[i, j] + " ");
                    }
            if (!result)
                Console.WriteLine("Ma tran khong co so nguyen to!");

        }

        static int findRowwPrime(int[,]a, int n, int m)
        {
            int result = -1;
            int Maxx = int.MinValue;
            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                    if (isPrime(a[i, j]))
                    {
                        count++;
                    }
                if (count > Maxx)
                {
                    Maxx = count;
                    result = i;
                }

            }
            return result;
                
        }

        public void Run()
        {
            Console.Write("Nhap hang: ");
            int n = Nhap();
            Console.Write("Nhap cot: ");
            int m = Nhap();
            int[,] arr = new int[n, m];
            inputArray(arr, n, m);

            Console.WriteLine("Ma tran vua nhap: ");
            outputArray(arr, n, m);

            //tim kiem phantu trong ma tran
            Console.Write("Nhap phan tu muon tim: ");
            int k = Nhap();
            findEle(arr, n, m, k);

            //In cac so nguyen to
            findPrime(arr, n, m);

            //tim hang co nhieu so nguyen to nhat
            Console.WriteLine("Hang co nhieu so nguyen to nhat: {0}",findRowwPrime(arr, n, m));
            
        }
    }
}
