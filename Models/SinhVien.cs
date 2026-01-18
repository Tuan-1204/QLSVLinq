using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVienLinq
{
    public class SinhVien
    {
        public string Masv { get; set; }
        public string Hoten { get; set; }
        public string Gioitinh { get; set; }

        public SinhVien() { }
        public SinhVien(string ma, string ten, string gt)
        {
            Masv = ma;
            Hoten = ten;
            Gioitinh = gt;
        }
    }
}
