using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2_ChauVanPhong_24521327
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            int n;
            while (true)
            {
                Console.WriteLine("-----------------------------");
                Console.Write("Nhap bai muon chay (1/2/3/4/5): ");
                n = int.Parse(Console.ReadLine());
                switch (n)
                {
                    case 1:
                        Bai1 bai1 = new Bai1();
                        bai1.Run();
                        break;
                    case 2:
                        Bai2 bai2 = new Bai2();
                        bai2.Run();
                        break;
                    case 3:
                        Bai3 bai3 = new Bai3();
                        bai3.Run();
                        break;
                    case 4:
                        Bai4 bai4 = new Bai4();
                        bai4.Run();
                        break;
                    case 5:
                        Bai5 bai5 = new Bai5();
                        bai5.Run();
                        break;
                }
                if (n < 1 || n > 5)
                    break;
            }
          
                
        }
    }
}
