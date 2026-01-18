using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVienLinq
{
    public class Diem
    {
        public string Masv { get; set; }
        public string Mamon { get; set; }
        public double DiemSo { get; set; }

        public Diem() { }
        public Diem(string maSV, string maMon, double diem)
        {
            Masv = maSV;
            Mamon = maMon;
            DiemSo = diem;
        }
    }
}
