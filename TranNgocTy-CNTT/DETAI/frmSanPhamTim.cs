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
    public partial class frmSanPhamTim : Form
    {
        public frmSanPhamTim()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(DialogResult == DialogResult.Yes)
            {
                frmHeThong f = new frmHeThong();
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
        }

        private void frmSanPhamTim_Load(object sender, EventArgs e)
        {

        }
    }
}
