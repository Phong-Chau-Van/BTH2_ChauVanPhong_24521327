using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BTH2_ChauVanPhong_24521327
{
    public class Bai4
    {
        public class PhanSo : IComparable<PhanSo>
        {
            public int Tu { get; set; }
            public int Mau { get; set; }

            public PhanSo(int tu = 0, int mau = 1)
            {
                while (true)
                {
                    if (mau == 0)
                    {
                        Console.WriteLine("Mau khong the bang 0, nhap lai mau so: ");
                        mau = int.Parse(Console.ReadLine());
                    }
                    else break;

                }
                Tu = tu;
                Mau = mau;
                RutGon();
            }

            private void RutGon()
            {
                int gcd = UCLN(Math.Abs(Tu), Math.Abs(Mau));
                if (gcd == 0) gcd = 1;
                Tu /= gcd;
                Mau /= gcd;
                if (Mau < 0)
                {
                    Tu = -Tu;
                    Mau = -Mau;
                }
            }

            private int UCLN(int a, int b)
            {
                if (a == 0 && b == 0) return 0;
                if (a == 0) return b;
                if (b == 0) return a;

                while (b != 0)
                {
                    int r = a % b;
                    a = b;
                    b = r;
                }
                return a;
            }

            public override string ToString()
            {
                return $"{Tu}/{Mau}";
            }

            public static PhanSo operator +(PhanSo a, PhanSo b)
            {
                return new PhanSo(a.Tu * b.Mau + b.Tu * a.Mau, a.Mau * b.Mau);
            }

            public static PhanSo operator -(PhanSo a, PhanSo b)
            {
                return new PhanSo(a.Tu * b.Mau - b.Tu * a.Mau, a.Mau * b.Mau);
            }

            public static PhanSo operator *(PhanSo a, PhanSo b)
            {
                return new PhanSo(a.Tu * b.Tu, a.Mau * b.Mau);
            }

            public static PhanSo operator /(PhanSo a, PhanSo b)
            {
                if (b.Tu == 0)
                    throw new DivideByZeroException("khong the chia het cho phan so co tu = 0!");
                return new PhanSo(a.Tu * b.Mau, a.Mau * b.Tu);
            }

            public double GiaTri()
            {
                return (double)Tu / Mau;
            }

            public int CompareTo(PhanSo other)
            {
                double val1 = this.GiaTri();
                double val2 = other.GiaTri();
                if (val1 > val2) return 1;
                else if (val1 < val2) return -1;
                else return 0;
            }
        }

        static PhanSo NhapPhanSo()
        {
            Console.Write("Nhap tu so: ");
            int tu = int.Parse(Console.ReadLine());
            Console.Write("Nhap mau so: ");
            int mau = int.Parse(Console.ReadLine());
            return new PhanSo(tu, mau);
        }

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

        static void NhapdsPS(PhanSo[] arr, int n)
        {
            for (int i = 0;i <n; i++)
            {
                Console.WriteLine("Nhap phan so thu {0}: ", i + 1);
                arr[i] = NhapPhanSo();
            }
        }

        static void findMaxPS(PhanSo[] arr, int n)
        {
            PhanSo Maxx = arr[0];
            foreach (PhanSo p in arr)
            {
                if (p.GiaTri() > Maxx.GiaTri())
                    Maxx = p;
            }
            Console.WriteLine("Phan so lon nhat: {0}/{1}", Maxx.Tu, Maxx.Mau);
        }

        public void Run()
        {
            Console.WriteLine("Nhap phan so thu nhat: ");
            PhanSo ps1 = NhapPhanSo();
            Console.WriteLine("Nhap phan so thu hai: ");
            PhanSo ps2 = NhapPhanSo();

            Console.WriteLine("Ket qua phep tinh: ");
            Console.WriteLine("Tong: " + (ps1 + ps2));
            Console.WriteLine("Hieu: " + (ps1 - ps2));
            Console.WriteLine("Tich: " + (ps1 * ps2));
            Console.WriteLine("Thuong: " + (ps1 / ps2));

            Console.WriteLine("Nhap so phan so: ");
            int n = Nhap();
            PhanSo[] dsPhanSo = new PhanSo[n];
            NhapdsPS(dsPhanSo, n);

            findMaxPS(dsPhanSo, n);

            Array.Sort(dsPhanSo);
            Console.WriteLine("\nDay phan so tang dan:");
            foreach (PhanSo p in dsPhanSo)
                Console.Write(p + "  ");

            Console.WriteLine();

        }
    }
}
