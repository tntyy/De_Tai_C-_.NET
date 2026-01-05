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
    public partial class frmDoiMK : Form
    {
        public frmDoiMK()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            frmQuangLy ql = new frmQuangLy();
            this.Hide();
            ql.ShowDialog();
            this.Close();
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            if(KiemTra())
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    

                    TaiKhoan tk = (from t in db.TaiKhoans
                                   where t.TenDangNhap == txtTenTK.Text && t.MatKhau == txtMatKhauCu.Text
                                   select t).FirstOrDefault();
                    if (tk != null)
                    {
                        tk.MatKhau = txtMKMoi.Text;
                        db.SubmitChanges();
                        MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtTenTK.Text = "";
                        txtMatKhauCu.Text = "";
                        txtMKMoi.Text = "";
                        txtNhapLaiMKMoi.Text = "";

                        frmQuangLy ql = new frmQuangLy();
                        this.Hide();
                        ql.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTenTK.Focus();
                    }
                }
            }
        }

        public bool KiemTra()
        {
            if (txtTenTK.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTK.Focus();
                return false;
            }
            else if (txtMatKhauCu.Text == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauCu.Focus();
                return false;
            }
            else if (txtMKMoi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMKMoi.Focus();
                return false;
            }
            else if (txtNhapLaiMKMoi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập lại mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNhapLaiMKMoi.Focus();
                return false;
            }
            else if (txtMKMoi.Text != txtNhapLaiMKMoi.Text)
            {
                MessageBox.Show("Mật khẩu mới không trùng khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMKMoi.Focus();
                return false;
            }
            return true;
        }

        private void chkAnHien_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAnHien.Checked)
            {
                txtMatKhauCu.UseSystemPasswordChar = false;
                txtMKMoi.UseSystemPasswordChar = false;
                txtNhapLaiMKMoi.UseSystemPasswordChar = false;
                // hiển thị mật khẩu
            }
            else
            {
                txtMatKhauCu.UseSystemPasswordChar = true;
                txtMKMoi.UseSystemPasswordChar = true;
                txtNhapLaiMKMoi.UseSystemPasswordChar = true;
                // ẩn mật khẩu
            }
        }

        private void frmDoiMK_Load(object sender, EventArgs e)
        {

        }
    }
}
