using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2_ChauVanPhong_24521327
{
    public class Bai5
    {
        //Khu dat
        public class BatDongSan
        {
            public string DiaDiem { get; set; }
            public double GiaBan { get; set; }
            public double DienTich { get; set; }

            public BatDongSan(string diaDiem = "", double giaBan = 0, double dienTich = 0) 
            {
                DiaDiem = diaDiem;
                GiaBan = giaBan;
                DienTich = dienTich;
            }

            public virtual void Nhap()
            {
                Console.Write("Nhap dia diem: ");
                DiaDiem = Console.ReadLine();
                Console.Write("Nhap gia ban (VND): ");
                GiaBan = double.Parse(Console.ReadLine());
                Console.Write("Nhap dien tich (m2): ");
                DienTich = double.Parse(Console.ReadLine());
            }

            public virtual void Xuat()
            {
                Console.WriteLine("Dia diem: " + DiaDiem);
                Console.WriteLine("Gia ban: " + GiaBan);
                Console.WriteLine("Dien tich: " + DienTich);

            }
        }

        public class KhuDat : BatDongSan
        {
            public override void Xuat()
            {
                Console.Write("Khu dat - ");
                base.Xuat();
            }
        }

        public class NhaPho : BatDongSan 
        {
            public int NamXD { get; set; }
            public int SoTang { get; set; }

            public override void Nhap()
            {
                base.Nhap();
                Console.Write("Nhap nam xay dung: ");
                NamXD = int .Parse(Console.ReadLine());
                Console.Write("Nhap so tang: ");
                SoTang = int .Parse(Console.ReadLine());
            }

            public override void Xuat()
            {
                Console.Write("Nha pho - ");
                base.Xuat();
                Console.WriteLine("Nam xay dung: " + NamXD);
                Console.WriteLine("So tang: " + SoTang);
            }
        }
        
        public class ChungCu : BatDongSan
        {
            public int Tang { get; set; }
            public override void Nhap()
            {
                base.Nhap();
                Console.Write("Nhap tang: ");
                Tang = int .Parse(Console.ReadLine());
            }

            public override void Xuat()
            {
                Console.Write("Chung cu - ");
                base.Xuat();
                Console.WriteLine("Tang: " + Tang);
            }
        }

        public void Run ()
        {
            double giaKhuDat = 0, giaNhaPho = 0, giaChungCu = 0;
            List<BatDongSan> ds = new List<BatDongSan>();
            Console.WriteLine("Nhap vao so luong bat dong san: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Nhap kieu bat dong san: 1.Khu dat\t2.Nha pho\t3.Chung cu");
            int i = 0;
            while ( i < n)
            {
                Console.Write("Nhap bat dong san thu {0}: ", i + 1);
                int k = int.Parse(Console.ReadLine());
                switch (k)
                {
                    case 1:
                        KhuDat khudat = new KhuDat();
                        khudat.Nhap();
                        ds.Add(khudat);
                        giaKhuDat += khudat.GiaBan;
                        i++;
                        break;
                    case 2:
                        NhaPho nhaPho = new NhaPho();
                        nhaPho.Nhap();
                        ds.Add(nhaPho);
                        giaNhaPho += nhaPho.GiaBan;
                        i++;
                        break;
                    case 3:
                        ChungCu chungcu = new ChungCu();
                        chungcu.Nhap();
                        ds.Add(chungcu);
                        giaChungCu += chungcu.GiaBan;
                        i++;
                        break;
                    default:
                        Console.WriteLine("Kieu bat dong san khong hop le!");
                        break;
                }
                
            }

            //Xuat danh sach bat dong san
            Console.WriteLine("Danh sach bat dong san: ");
            foreach (var bds in ds)
            {
                Console.WriteLine("-----------------------------");
                bds.Xuat();                
            }
                

            //Xuat gia ban tung loai bat dong san
            Console.WriteLine("Gia cac loai bat dong san la:\n1.Khu dat: {0}\n2.Nha pho: {1}\n3.Chung cu: {2}", giaKhuDat, giaNhaPho, giaChungCu);

            //Danh sach thoa dieu kien khu dat va nha pho
            Console.WriteLine("\n---Danh sach thoa ---");
            foreach (var bds in ds)
            {
                if (bds is KhuDat && bds.DienTich > 100)
                    bds.Xuat();
                if (bds is NhaPho)
                {
                    NhaPho np = (NhaPho) bds;
                    if (np.DienTich > 60 && np.NamXD >= 2019)
                    bds.Xuat();
                }
                    
            }

            //Tim cac bat dong san thoa dieu kien tim
            Console.Write("Nhap dia diem can tim: ");
            string keyword = Console.ReadLine().ToLower();
            Console.Write("Nhap gia can tim: ");
            double giaTim = double.Parse(Console.ReadLine());
            Console.Write("Nhap dien tich can tim: ");
            double dtTim = double.Parse(Console.ReadLine());
            Console.WriteLine("Danh sach cac bat dong san thoa dieu kien tim: ");
            foreach (var bds in ds) 
            {
                if (bds.DiaDiem.ToLower().Contains(keyword) && bds.GiaBan <= giaTim && bds.DienTich >= dtTim && (bds is NhaPho || bds is ChungCu))
                {
                    bds.Xuat();
                    Console.WriteLine("-------------------------------------");
                }
                    
            }
        }
    }
}
