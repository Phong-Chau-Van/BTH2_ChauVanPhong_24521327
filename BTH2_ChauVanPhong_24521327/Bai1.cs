using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BTH2_ChauVanPhong_24521327
{
    public class Bai1
    {
        static bool isLeapYear(int year)
        {
            if (year % 400 == 0) return true;
            if (year % 100 == 0) return false;
            if (year % 4 == 0) return true;
            return false;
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

        static bool islegit(int Thang, int Nam)
        {
            if (Nam < 1) return false;
            if (Thang < 1 || Thang > 12) return false;
            return true;
        }
        static int DaysinMonth(int Thang, int Nam)
        {
            bool leafyear = isLeapYear(Nam);
            switch (Thang)
            {
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;
                    
                case 2:
                    if (leafyear)
                        return 29;
                    else return 28;
                    
                default:
                    return 31;
            }

        }

        static int FirstDayOfMonth(int Thang, int Nam)
        {
            int Ngay = 1;

            if (Thang <= 2)
            {
                Thang += 12;
                Nam -= 1;
            }

            int K = Nam % 100;
            int J = Nam / 100;

            int h = (Ngay + (13 * (Thang + 1) / 5) + K + (K / 4) + (J / 4) + 5 * J) % 7;

            return (h + 6) % 7;
        }
        public void Run()
        {
            int Thang, Nam;
            while (true)
            {
                Console.WriteLine("Nhap thang: ");
                Thang = Nhap();
                Console.WriteLine("Nhap nam: ");
                Nam = Nhap();

                if (islegit(Thang, Nam))
                    break;
            }
            int NgayTrongThang = DaysinMonth(Thang, Nam);
            int ThuDautien = FirstDayOfMonth(Thang, Nam);
            
            Console.WriteLine("Sun\tMon\tTue\tWed\tThu\tFri\tSat");

            int Count = 0;
            for (int i = 0; i < ThuDautien; i++)
            {
                Console.Write("\t");
                Count++;
            }

            for (int Ngay = 1; Ngay <= NgayTrongThang; Ngay++)
            {
                
                Console.Write(Ngay.ToString("D2") + "\t");
                Count++;
                if (Count % 7 == 0)
                    Console.WriteLine();

            }
            Console.WriteLine();
        }
    }
}

