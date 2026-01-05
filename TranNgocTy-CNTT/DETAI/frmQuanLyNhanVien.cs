
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace DETAI
{
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            
        }

        

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnThoatNV_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                frmHeThong fr = new frmHeThong();
                this.Hide();
                fr.ShowDialog();
                this.Close();
            }
        }

        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {

        }
    }
}
