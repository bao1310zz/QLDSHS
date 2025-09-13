using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDSHS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            List<hocSinh> students = new List<hocSinh>()
            {
                new hocSinh(){ Id = 1, Name = "An", Age = 24 },
                new hocSinh(){ Id = 2, Name = "Khang", Age = 15 },
                new hocSinh(){ Id = 3, Name = "Chip", Age = 21 },
                new hocSinh(){ Id = 4, Name = "Anh", Age = 18 },
                new hocSinh(){ Id = 5, Name = "Beo", Age = 12 }
            };

            quanLyHocSinh manager = new quanLyHocSinh(students);

            manager.inTatCa();
            manager.inTuoi15den18();
            manager.inTenBatDauBangChuA();
            manager.inTongTuoi();
            manager.inTuoiLonNhat();
            manager.sapXepTuoiTangDan();
        }
    }
}
