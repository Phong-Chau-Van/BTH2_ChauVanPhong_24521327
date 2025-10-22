using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2_ChauVanPhong_24521327
{
    public class Bai2
    {
        public void Run()
        {
            
            Console.Write("Nhap duong dan thu muc: ");
            string path = Console.ReadLine();

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Thu muc khong ton tai!");
                return;
            }

            Console.WriteLine($"\nNoi dung thu muc: {path}\n");
            LietKeThuMuc(path, 0);
        }

        
        private void LietKeThuMuc(string path, int level)
        {
            string indent = new string(' ', level * 4); 

            
            string[] directories = Directory.GetDirectories(path);
            foreach (string dir in directories)
            {
                Console.WriteLine($"{indent}[+] {Path.GetFileName(dir)}");
                LietKeThuMuc(dir, level + 1); 
            }

            
            string[] files = Directory.GetFiles(path);
            foreach (string file in files)
            {
                Console.WriteLine($"{indent}    - {Path.GetFileName(file)}");
            }
        }
    }
}
