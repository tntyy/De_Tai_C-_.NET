using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DETAI
{
    public partial class frmHeThong : Form
    {
        public frmHeThong()
        {
            InitializeComponent();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void tìmKiếmToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void hỗTrợToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void frmHeThong_Load(object sender, EventArgs e)
        {

        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDangNhap fr = new frmDangNhap();
           
        }

        private void hàngHóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmQuanLyHangHoa fr = new frmQuanLyHangHoa();
            
            
            fr.Show();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyNhanVien fr = new frmQuanLyNhanVien();
           
            fr.Show();
        }

        private void lenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLenDon fr = new frmLenDon();
         
            fr.Show();
        }

        private void nhânViênToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmThongKe fr = new frmThongKe();
          
            fr.Show();
        }

        private void nhânViênToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmTimKiemNhanVien fr = new frmTimKiemNhanVien();
            fr.MdiParent = this;
            fr.Show();
        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTimKiemNhanVien fr = new frmTimKiemNhanVien();
            fr.MdiParent = this;
            fr.Show();
        }
    }
}
