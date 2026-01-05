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
    public partial class frmQuanLyNguoiDung : Form
    {
        public frmQuanLyNguoiDung()
        {
            InitializeComponent();
        }

        private void btnTiep_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            txtTim.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (di == DialogResult.Yes)
            {
                Close();
            }
        }

        private void frmQuanLyNguoiDung_Load(object sender, EventArgs e)
        {
            HienDSNguoiDung();
        }
        
        private void HienDSNguoiDung()
        {
            using (CSDLDataContext db = new CSDLDataContext())
            {
                dataQLNguoiDung.DataSource = from nd in db.TaiKhoans
                                           select new
                                           {
                                               nd.TenDangNhap,
                                               nd.MatKhau
                                               
                                           };
                HienChinhTieuDe();
            }
        }
        private void HienChinhTieuDe()
        {
            dataQLNguoiDung.Columns[0].HeaderText = "Tên đăng nhập";
            dataQLNguoiDung.Columns[0].Width = 250;
            dataQLNguoiDung.Columns[1].HeaderText = "Mật khẩu";
            dataQLNguoiDung.Columns[1].Width = 300;

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tim = txtTim.Text;
            if (txtTim.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTim.Focus();
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    dataQLNguoiDung.DataSource = from nd in db.TaiKhoans
                                                 where nd.TenDangNhap.Contains(tim)
                                                 select new
                                                 {
                                                     nd.TenDangNhap,
                                                     nd.MatKhau
                                                 };
                    HienChinhTieuDe();
                }
            }
        }
    }
}
