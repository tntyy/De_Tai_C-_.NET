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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtTenDN.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDN.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
            }
            else if (txtTenDN.Text == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    TaiKhoan tk = (from t in db.TaiKhoans
                                   where t.TenDangNhap == txtTenDN.Text && t.MatKhau == txtMatKhau.Text
                                   select t).FirstOrDefault();
                    if (tk != null)
                    {
                        frmQuangLy ql = new frmQuangLy();
                        this.Hide();
                        ql.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTenDN.Focus();
                    }
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(di == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy dk = new frmDangKy();
            this.Hide();
            dk.ShowDialog();
            this.Close();
        }

        private void chkAnHien_CheckedChanged(object sender, EventArgs e)
        {
            if(chkAnHien.Checked)
            {
                txtMatKhau.UseSystemPasswordChar = false;
                // hiển thị mật khẩu
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true;
                // ẩn mật khẩu
            }
        }
    }
}
