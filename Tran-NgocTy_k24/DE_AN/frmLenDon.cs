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
    public partial class frmMuaBan : Form
    {
        public frmMuaBan()
        {
            InitializeComponent();
            txtThanhTien.Enabled = false;
        }
        private void Lammoi()
        {
            txtDonGia.Clear();
            numSoLuong.Value = 0;
            cmbTenMy.SelectedIndex = -1;
        }

        private void frmLenDon_Load(object sender, EventArgs e)
        {
            HienTenMy();
        }
        private List<string> dsSanPhamDaChon = new List<string>(); // Lưu danh sách sản phẩm đã lưu

        private void HienThi()
        {
            using (CSDLDataContext db = new CSDLDataContext())
            {
                dataMonHang.DataSource = from n in db.HangHoaMys
                                         where dsSanPhamDaChon.Contains(n.TenMy) // Chỉ lấy sản phẩm đã lưu
                                         select new
                                         {
                                             n.TenMy,
                                             n.DonGia,
                                             n.SoLuong
                                         };
                HienChinhTieuDe();
            }
        }

        private void HienChinhTieuDe()
        {
            dataMonHang.Columns[0].HeaderText = "Tên mỹ phẩm";
            dataMonHang.Columns[0].Width = 250;
            dataMonHang.Columns[1].HeaderText = "Đơn giá";
            dataMonHang.Columns[1].Width = 250;
            dataMonHang.Columns[2].HeaderText = "Số lượng";
            dataMonHang.Columns[2].Width = 250;
           

        }

        private void HienTenMy()
        {
            cmbTenMy.Items.Clear(); // Xóa danh sách cũ để tránh lỗi trùng lặp

            using (CSDLDataContext db = new CSDLDataContext())
            {
                var query = from n in db.HangHoaMys
                            where n.TenMy != null // Đảm bảo không có giá trị NULL
                            select n.TenMy;

                foreach (var tenMy in query)
                {
                    cmbTenMy.Items.Add(tenMy);
                }
            }

            if (cmbTenMy.Items.Count > 0)
            {
                cmbTenMy.SelectedIndex = 0; // Chọn mục đầu tiên để tránh lỗi SelectedIndex -1
            }
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            using(CSDLDataContext db = new CSDLDataContext())
            {
                if (cmbTenMy.SelectedIndex == -1 || txtDonGia.Text == "" || numSoLuong.Value == 0)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbTenMy.Focus();
                    return;
                    
                }

                string tenMy = cmbTenMy.Text;

                HangHoaMy lenDon = (from n in db.HangHoaMys
                                    where n.TenMy == tenMy
                                    select n).FirstOrDefault();
                if(lenDon == null)
                {
                    lenDon = new HangHoaMy();
                    lenDon.TenMy = tenMy;
                    db.HangHoaMys.InsertOnSubmit(lenDon);
                }
                lenDon.TenMy = cmbTenMy.Text;
                lenDon.DonGia = int.Parse(txtDonGia.Text);
                lenDon.SoLuong = (int)numSoLuong.Value;

                db.SubmitChanges();

                if (!dsSanPhamDaChon.Contains(tenMy))
                {
                    dsSanPhamDaChon.Add(tenMy); // Thêm vào danh sách sản phẩm đã chọn
                }

                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                HienThi();
                TinhTien();

            }
            Lammoi();
            cmbTenMy.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cmbTenMy.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn mỹ phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    string tenMy = cmbTenMy.Text;
                    HangHoaMy lenDon = (from n in db.HangHoaMys
                                        where n.TenMy == tenMy
                                        select n).FirstOrDefault();
                    if (lenDon != null)
                    {
                        

                        if (dsSanPhamDaChon.Contains(tenMy))
                        {
                            dsSanPhamDaChon.Remove(tenMy); // Xóa khỏi danh sách sản phẩm đã chọn
                        }

                        MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HienThi();
                        TinhTien();
                    }
                }



            }
        }

        private void btnThoast_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void txtThanhTien_TextChanged(object sender, EventArgs e)
        {
            TinhTien();
        }

        private void TinhTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dataMonHang.Rows)
            {
                if (row.Cells[1].Value != null && row.Cells[2].Value != null)
                {
                    decimal donGia = Convert.ToDecimal(row.Cells[1].Value);
                    int soLuong = Convert.ToInt32(row.Cells[2].Value);
                    tongTien += donGia * soLuong;
                }
            }

            txtThanhTien.Text = tongTien.ToString(); // Hiển thị số tiền có dấu phân cách
        }

        private void dmuSoLuong_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void cmbTenMy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTenMy.SelectedItem == null) return; // Tránh lỗi khi chưa chọn gì

            using (CSDLDataContext db = new CSDLDataContext())
            {
                var query = (from n in db.HangHoaMys
                             where n.TenMy == cmbTenMy.Text
                             select n).FirstOrDefault();

                if (query != null)
                {
                    // Chuyển đổi DonGia từ decimal -> int một cách an toàn
                    txtDonGia.Text = Convert.ToInt32(query.DonGia).ToString();
                }
                else
                {
                    txtDonGia.Text = "0"; // Nếu không tìm thấy, đặt mặc định là 0
                }
            }
        }

        private void dataMonHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex == -1) return; // Tránh lỗi khi click vào header

            DataGridViewRow row = dataMonHang.Rows[e.RowIndex];
            cmbTenMy.Text = row.Cells[0].Value.ToString();
            txtDonGia.Text = row.Cells[1].Value.ToString();
            numSoLuong.Value = (int)row.Cells[2].Value;

        }

        private void btnThanhTien_Click(object sender, EventArgs e)
        {

        }
    }
}
