using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVienLinq
{
    public class Mon
    {
        public string Mamon { get; set; }
        public string Tenmon { get; set; }
        public int SoTC { get; set; }

        public Mon() { }
        public Mon(string ma, string ten, int tc)
        {
            Mamon = ma;
            Tenmon = ten;
            SoTC = tc;
        }
    }
}
