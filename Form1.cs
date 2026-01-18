using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;

namespace QuanLySinhVienLinq
{
    public partial class FMDI : Form
    {
        string pathSV = "Sinhvien.xml";
        string pathMon = "Mon.xml";
        string pathDiem = "Diem.xml";

        public FMDI()
        {
            InitializeComponent();
        }

        private void FMDI_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.ReadOnly = true;

            LoadFullData();
        }

        private void LoadFullData()
        {
            if (!File.Exists(pathSV) || !File.Exists(pathMon) || !File.Exists(pathDiem)) return;

            XElement sv = XElement.Load(pathSV);
            XElement mon = XElement.Load(pathMon);
            XElement diem = XElement.Load(pathDiem);

            var query = from d in diem.Elements("Diem")
                        join s in sv.Elements("SinhVien") on (string)d.Element("Masv") equals (string)s.Element("Masv")
                        join m in mon.Elements("Mon") on (string)d.Element("Mamon") equals (string)m.Element("Mamon")
                        select new
                        {
                            MaSV = (string)s.Element("Masv"),
                            HoTen = (string)s.Element("Hoten"),
                            GioiTinh = (string)s.Element("Gioitinh"),
                            MaMon = (string)m.Element("Mamon"), // --- BỔ SUNG CỘT NÀY ---
                            TenMon = (string)m.Element("Tenmon"),
                            SoTC = (string)m.Element("SoTC"),
                            Diem = (double)d.Element("DiemSo")
                        };
            dgvKetQua.DataSource = query.ToList();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
               
                XElement rootSV = XElement.Load(pathSV);
                bool existsSV = rootSV.Elements("SinhVien").Any(x => (string)x.Element("Masv") == txtMaSV.Text);
                if (!existsSV)
                {
                    rootSV.Add(new XElement("SinhVien",
                        new XElement("Masv", txtMaSV.Text),
                        new XElement("Hoten", txtHoTen.Text),
                        new XElement("Gioitinh", cboGioiTinh.Text)
                    ));
                    rootSV.Save(pathSV);
                }

               
                XElement rootMon = XElement.Load(pathMon);
                bool existsMon = rootMon.Elements("Mon").Any(x => (string)x.Element("Mamon") == txtMaMon.Text);
                if (!existsMon)
                {
                    rootMon.Add(new XElement("Mon",
                        new XElement("Mamon", txtMaMon.Text),
                        new XElement("Tenmon", txtTenMon.Text),
                        new XElement("SoTC", txtSoTC.Text)
                    ));
                    rootMon.Save(pathMon);
                }

                XElement rootDiem = XElement.Load(pathDiem);
                rootDiem.Add(new XElement("Diem",
                    new XElement("Masv", txtMaSV.Text),
                    new XElement("Mamon", txtMaMon.Text),
                    new XElement("DiemSo", txtDiem.Text.Replace(',', '.'))
                ));
                rootDiem.Save(pathDiem);

                
                LoadFullData();
                MessageBox.Show("Thêm dữ liệu thành công vào hệ thống!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
               
                XElement rootSV = XElement.Load(pathSV);
                var sv = rootSV.Elements("SinhVien").FirstOrDefault(x => (string)x.Element("Masv") == txtMaSV.Text);
                if (sv != null)
                {
                    sv.SetElementValue("Hoten", txtHoTen.Text);
                    sv.SetElementValue("Gioitinh", cboGioiTinh.Text);
                    rootSV.Save(pathSV);
                }

              
                XElement rootDiem = XElement.Load(pathDiem);
                var item = rootDiem.Elements("Diem").FirstOrDefault(x =>
                    (string)x.Element("Masv") == txtMaSV.Text && (string)x.Element("Mamon") == txtMaMon.Text);

                if (item != null)
                {
                    item.Element("DiemSo").Value = txtDiem.Text.Replace(',', '.');
                    rootDiem.Save(pathDiem);
                    LoadFullData();
                    MessageBox.Show("Cập nhật thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi sửa: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                XElement rootDiem = XElement.Load(pathDiem);
                var entries = rootDiem.Elements("Diem").Where(x =>
                    (string)x.Element("Masv") == txtMaSV.Text && (string)x.Element("Mamon") == txtMaMon.Text);

                if (entries.Any())
                {
                    entries.Remove();
                    rootDiem.Save(pathDiem);
                    LoadFullData();
                    MessageBox.Show("Đã xóa dòng điểm này!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
        }

        private void btnInBangDiem_Click(object sender, EventArgs e)
        {
            XElement mon = XElement.Load(pathMon);
            XElement diem = XElement.Load(pathDiem);

            dgvKetQua.DataSource = (from d in diem.Elements("Diem")
                                    join m in mon.Elements("Mon") on (string)d.Element("Mamon") equals (string)m.Element("Mamon")
                                    where (string)d.Element("Masv") == txtMaSV.Text
                                    select new
                                    {
                                        MaSV = (string)d.Element("Masv"),
                                        TenMon = (string)m.Element("Tenmon"),
                                        Diem = (double)d.Element("DiemSo")
                                    }).ToList();
        }

        private void btnInSVThiLai_Click(object sender, EventArgs e)
        {
            XElement sv = XElement.Load(pathSV);
            XElement mon = XElement.Load(pathMon);
            XElement diem = XElement.Load(pathDiem);

            dgvKetQua.DataSource = (from d in diem.Elements("Diem")
                                    join s in sv.Elements("SinhVien") on (string)d.Element("Masv") equals (string)s.Element("Masv")
                                    join m in mon.Elements("Mon") on (string)d.Element("Mamon") equals (string)m.Element("Mamon")
                                    where (string)m.Element("Tenmon") == "Lập trình Service" && (double)d.Element("DiemSo") < 5
                                    select new
                                    {
                                        MaSV = (string)s.Element("Masv"),
                                        HoTen = (string)s.Element("Hoten"),
                                        GioiTinh = (string)s.Element("Gioitinh"),
                                        Diem = (double)d.Element("DiemSo")
                                    }).ToList();
        }

        private void btnInSVDiemCao_Click(object sender, EventArgs e)
        {
            XElement sv = XElement.Load(pathSV);
            XElement diem = XElement.Load(pathDiem);

            var groupDiem = from d in diem.Elements("Diem")
                            group d by (string)d.Element("Masv") into g
                            select new { MaSV = g.Key, DTB = g.Average(x => (double)x.Element("DiemSo")) };

            dgvKetQua.DataSource = (from d in groupDiem
                                    join s in sv.Elements("SinhVien") on d.MaSV equals (string)s.Element("Masv")
                                    where d.DTB > 6.5
                                    select new
                                    {
                                        MaSV = d.MaSV,
                                        HoTen = (string)s.Element("Hoten"),
                                        GioiTinh = (string)s.Element("Gioitinh"),
                                        DiemTB = Math.Round(d.DTB, 2)
                                    }).ToList();
        }

        private void dgvKetQua_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKetQua.Rows[e.RowIndex];

               
                txtMaSV.Text = row.Cells["MaSV"].Value?.ToString();

               
                if (dgvKetQua.Columns.Contains("MaMon"))
                    txtMaMon.Text = row.Cells["MaMon"].Value?.ToString();

                
                if (dgvKetQua.Columns.Contains("HoTen")) txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                if (dgvKetQua.Columns.Contains("Diem")) txtDiem.Text = row.Cells["Diem"].Value?.ToString();
                if (dgvKetQua.Columns.Contains("GioiTinh")) cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
                if (dgvKetQua.Columns.Contains("TenMon")) txtTenMon.Text = row.Cells["TenMon"].Value?.ToString();
                if (dgvKetQua.Columns.Contains("SoTC")) txtSoTC.Text = row.Cells["SoTC"].Value?.ToString();
            }
        }
    }
}