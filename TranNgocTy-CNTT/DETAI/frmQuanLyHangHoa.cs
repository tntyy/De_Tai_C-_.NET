
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DETAI
{
    public partial class frmQuanLyHangHoa : Form
    {
        public frmQuanLyHangHoa()
        {
            InitializeComponent();
           
        }

       
        private void btnThoat_Click(object sender, EventArgs e) 
        {
           DialogResult dialog = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                frmHeThong fr = new frmHeThong();
                this.Hide();
                fr.ShowDialog();
               
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmQuanLyHangHoa_Load(object sender, EventArgs e)
        {

        }
    }
}
