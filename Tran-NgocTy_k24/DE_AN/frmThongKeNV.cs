using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DE_AN
{
    public partial class frmThongKeNV : Form
    {
        public frmThongKeNV()
        {
            InitializeComponent();
            txtSoLuong.Enabled = false;
        }

        private void frmThongKeNV_Load(object sender, EventArgs e)
        {
            HienThi();
            HienThiTieuDe();    
        }

        private void HienThi()
        {
            using(CSDLDataContext db = new CSDLDataContext())
            {
                cmbChucVu.DataSource = db.ChucVus.ToList();
                cmbChucVu.DisplayMember = "TenChucVu";
                cmbChucVu.ValueMember = "MaChucVu";
            }
        }

        private void HienThiTieuDe()
        {
            dataThongKe.Columns[0].HeaderText = "Mã nhân viên";
            dataThongKe.Columns[0].Width = 100;
            dataThongKe.Columns[1].HeaderText = "Họ tên";
            dataThongKe.Columns[1].Width = 150;
            dataThongKe.Columns[2].HeaderText = "Ngày sinh";
            dataThongKe.Columns[2].Width = 170;
            dataThongKe.Columns[3].HeaderText = "Giới Tính";
            dataThongKe.Columns[3].Width = 50;
            dataThongKe.Columns[4].HeaderText = "Địa chỉ";
            dataThongKe.Columns[4].Width = 140;
            dataThongKe.Columns[5].HeaderText = "Số điện thoại";
            dataThongKe.Columns[5].Width = 140;
        }


        private void btnThongKe_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult re = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(re == DialogResult.Yes)
            {
                Close();
            }
        }


        public static string MaChucVuds = "";
        private void cmbChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbChucVu.SelectedIndex == -1)
            {
                return;
            }

            MaChucVuds = cmbChucVu.SelectedValue.ToString();

            HienThiDS(MaChucVuds);

        }
        private void HienThiDS(string MaChuVu)
        {
            using (CSDLDataContext db = new CSDLDataContext())
            {
                int tong = 1;
                var ds = from nv in db.NhanViens
                         where nv.MaChucVu == MaChuVu // Lọc theo chức vụ
                         select new
                         {
                             nv.MaNV,
                             nv.HoTen,
                             nv.NgaySinh,
                             GioiTinh = (bool)nv.GioiTinh ? "Nam" : "Nữ", // Hiển thị Nam/Nữ thay vì true/false
                             nv.DiaChi,
                             nv.DienThoai,
                             nv.MaChucVu
                             
                         };
                foreach (var item in ds)
                {
                    txtSoLuong.Text = (tong++).ToString();
                }
                dataThongKe.DataSource = ds.ToList();

            }
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void dataThongKe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
    }
}
