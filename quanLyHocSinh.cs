using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDSHS
{
    internal class quanLyHocSinh
    {
        private List<hocSinh> students;

        public quanLyHocSinh(List<hocSinh> students)
        {
            this.students = students;
        }

        public void inTatCa()
        {
            Console.WriteLine("Danh sách học sinh:");
            var query = from s in students select s;
            foreach (var s in query)
                Console.WriteLine(s);
        }

        public void inTuoi15den18()
        {
            Console.WriteLine("\nHọc sinh có tuổi từ 15 đến 18:");
            var query = from s in students
                        where s.Age >= 15 && s.Age <= 18
                        select s;
            foreach (var s in query)
                Console.WriteLine(s);
        }

        public void inTenBatDauBangChuA()
        {
            Console.WriteLine("\nHọc sinh có tên bắt đầu bằng chữ 'A':");
            var query = from s in students
                        where s.Name.StartsWith("A")
                        select s;
            foreach (var s in query)
                Console.WriteLine(s);
        }

        public void inTongTuoi()
        {
            int totalAge = (from s in students select s.Age).Sum();
            Console.WriteLine($"\nTổng tuổi: {totalAge}");
        }
        public void inTuoiLonNhat()
        {
            int maxAge = (from s in students select s.Age).Max();
            var query = from s in students
                        where s.Age == maxAge
                        select s;
            Console.WriteLine("\nHọc sinh có tuổi lớn nhất:");
            foreach (var s in query)
                Console.WriteLine(s);
        }
        public void sapXepTuoiTangDan()
        {
            Console.WriteLine("\nDanh sách sau khi sắp xếp theo tuổi tăng dần:");
            var query = from s in students
                        orderby s.Age
                        select s;
            foreach (var s in query)
                Console.WriteLine(s);
        }
    }
}
