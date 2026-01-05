using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DE_AN
{
    public partial class frmQuanLyHangHoa : Form
    {
        public frmQuanLyHangHoa()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (di == DialogResult.Yes)
            {
                Close();
            }
        }

        private void frmQuanLyHangHoa_Load(object sender, EventArgs e)
        {
            HienDSHangHoa();
        }

        private void HienDSHangHoa()
        {
            using(CSDLDataContext db = new CSDLDataContext())
            {
                dataChiTietThongTin.DataSource = from hh in db.HangHoaMys
                                                 select new
                                                 {
                                                     hh.MaMy,
                                                     hh.TenMy,
                                                     hh.DonGia,
                                                     hh.SoLuong,
                                                     hh.NhaXuatBan
                                                 };
                HienChinhTieuDe();
            }
        }

        private void HienChinhTieuDe()
        {
            dataChiTietThongTin.Columns[0].HeaderText = "Mã Mỳ";
            dataChiTietThongTin.Columns[0].Width = 130;
            dataChiTietThongTin.Columns[1].HeaderText = "Tên Mỳ";
            dataChiTietThongTin.Columns[1].Width = 180;
            dataChiTietThongTin.Columns[2].HeaderText = "Đơn giá";
            dataChiTietThongTin.Columns[2].Width = 130;
            dataChiTietThongTin.Columns[3].HeaderText = "Số lượng";
            dataChiTietThongTin.Columns[3].Width = 130;
            dataChiTietThongTin.Columns[4].HeaderText = "Mã nhà cung cấp";
            dataChiTietThongTin.Columns[4].Width = 210;

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            using(CSDLDataContext db = new CSDLDataContext())
            {
                string maMy = txtMaMy.Text;

                HangHoaMy hh = (from h in db.HangHoaMys
                                where h.MaMy == maMy
                                select h).FirstOrDefault();
                if (hh == null)
                {
                    hh = new HangHoaMy();
                    hh.MaMy = maMy;
                    db.HangHoaMys.InsertOnSubmit(hh);
                }
                hh.MaMy = txtMaMy.Text;
                hh.TenMy = txtTenMy.Text;
                hh.DonGia = decimal.Parse(txtDonGia.Text);
                hh.SoLuong = int.Parse(txtSoLuong.Text);
                hh.NhaXuatBan = txtNhaXB.Text;
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                db.SubmitChanges();


            }
            LamMoi();
        }

        private void LamMoi()
        {
           txtMaMy.Clear();
            txtTenMy.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
           txtNhaXB.Clear();

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string keyword = txtMaMy.Text.Trim();

            if(keyword == "")
            {
                MessageBox.Show("Vui lòng nhập mã mỳ cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {

                    var ds = from hh in db.HangHoaMys
                             where hh.MaMy == keyword
                             select hh;


                    if (!ds.Any())
                    {
                        MessageBox.Show("Không tìm thấy hàng hóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    dataChiTietThongTin.DataSource = ds;
                }
                txtMaMy.Focus();
            }
        }

        private void dataChiTietThongTin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            DataGridViewRow row = dataChiTietThongTin.Rows[e.RowIndex];
            txtMaMy.Text = row.Cells[0].Value.ToString();
            txtTenMy.Text = row.Cells[1].Value.ToString();
            txtDonGia.Text = row.Cells[2].Value.ToString();
            txtSoLuong.Text = row.Cells[3].Value.ToString();
            txtNhaXB.Text = row.Cells[4].Value.ToString();

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaMy.Text == "")
            {
                MessageBox.Show("Vui lòng chọn hàng hóa cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    string maMy = txtMaMy.Text;
                    HangHoaMy hh = (from h in db.HangHoaMys
                                    where h.MaMy == maMy
                                    select h).FirstOrDefault();
                    if (hh != null)
                    {
                        try
                        {
                            db.HangHoaMys.DeleteOnSubmit(hh);
                            db.SubmitChanges();
                            HienDSHangHoa();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message);
                        }
                    }
                }
                txtMaMy.Focus();
            }
        }

        private void btnTiep_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn tiếp tục không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (di == DialogResult.Yes)
            {
                LamMoi();
                txtMaMy.Focus();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
