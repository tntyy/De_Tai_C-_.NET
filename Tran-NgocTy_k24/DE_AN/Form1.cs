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
    public partial class frmQuangLy : Form
    {
        public frmQuangLy()
        {
            InitializeComponent();
        }

        private void nhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDangNhap dn = new frmDangNhap();
            this.Hide();
            dn.ShowDialog();
            this.Close();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (di == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void đổiMậtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoiMK mk = new frmDoiMK();
            this.Hide();
            mk.ShowDialog();
            this.Close();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuangLyNV ql = new frmQuangLyNV();
        
            ql.MdiParent = this;

            ql.Show();
            
        }

        private void hàngHóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyHangHoa frmQuanLyHangHoa = new frmQuanLyHangHoa();
            frmQuanLyHangHoa.MdiParent = this;
            frmQuanLyHangHoa.Show();
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThongKeNV tk = new frmThongKeNV();
            tk.MdiParent = this;
            tk.Show();
        }

        private void lênĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void mneMuaBan_Click(object sender, EventArgs e)
        {
            frmMuaBan ld = new frmMuaBan();
            ld.MdiParent = this;
            ld.Show();
        }

        private void quảngLýNgườiDùngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyNguoiDung qlnd = new frmQuanLyNguoiDung();
            qlnd.MdiParent = this;
            qlnd.Show();
        }

        private void frmQuangLy_Load(object sender, EventArgs e)
        {
        }

        private void quảngLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
