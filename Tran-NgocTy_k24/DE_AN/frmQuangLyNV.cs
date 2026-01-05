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
    public partial class frmQuangLyNV : Form
    {
        public frmQuangLyNV()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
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

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if(txtMaNV.Text == "" || txtHoTen.Text == "" || txtDiaChi.Text == "" || txtDienThoai.Text == "" || txtChuVu.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    string maNV = txtMaNV.Text; //Lấy mã nhân viên

                    NhanVien nv = (from n in db.NhanViens
                                   where n.MaNV == maNV
                                   select n).FirstOrDefault();

                    if (nv == null)
                    {
                        nv = new NhanVien();
                        nv.MaNV = maNV;
                        db.NhanViens.InsertOnSubmit(nv);
                    }

                    nv.MaNV = txtMaNV.Text;
                    nv.HoTen = txtHoTen.Text;
                    nv.NgaySinh = dateNgaySinh.Value;
                    nv.GioiTinh = radNam.Checked;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.DienThoai = txtDienThoai.Text;
                    nv.MaChucVu = txtChuVu.Text;

                    db.SubmitChanges();
                    MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDS(MaLopDuocChon);
                }

                LamMoi();
            }
        }

        private void LamMoi()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            dateNgaySinh.Value = DateTime.Now;
            radNam.Checked = true;
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtChuVu.Clear(); // Đặt lại chức vụ về rỗng
        }


        private void HienThiChuVu()
        {
            using (CSDLDataContext db = new CSDLDataContext())
            {
                lstChuVu.DataSource = db.ChucVus.ToList();
                lstChuVu.DisplayMember = "TenChucVu"; // Hiển thị tên chức vụ
                lstChuVu.ValueMember = "MaChucVu"; // Giá trị là mã chức vụ
            }
        }


        private void frmQuangLyNV_Load(object sender, EventArgs e)
        {
            HienThiChuVu();
            HienThiTieuDe();
        }
        private void HienThiTieuDe()
        {
            dataChiTietTT.Columns[0].HeaderText = "Mã nhân viên";
            dataChiTietTT.Columns[0].Width = 100;
            dataChiTietTT.Columns[1].HeaderText = "Họ tên";
            dataChiTietTT.Columns[1].Width = 150;
            dataChiTietTT.Columns[2].HeaderText = "Ngày sinh";
            dataChiTietTT.Columns[2].Width = 170;
            dataChiTietTT.Columns[3].HeaderText = "Giới Tính";
            dataChiTietTT.Columns[3].Width = 50;
            dataChiTietTT.Columns[4].HeaderText = "Địa chỉ";
            dataChiTietTT.Columns[4].Width = 140;
            dataChiTietTT.Columns[5].HeaderText = "Số điện thoại";
            dataChiTietTT.Columns[5].Width = 140;
        }

        public static string MaLopDuocChon = "";
        private void lstChuVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstChuVu.SelectedValue == null)
            {
                return;
            }

            MaLopDuocChon = lstChuVu.SelectedValue.ToString();

            HienThiDS(MaLopDuocChon);

        }

        private void HienThiDS(string maChucVu)
        {
            using (CSDLDataContext db = new CSDLDataContext())
            {
                var ds = from nv in db.NhanViens
                         where nv.MaChucVu == maChucVu // Lọc theo chức vụ
                         select new
                         {
                             nv.MaNV,
                             nv.HoTen,
                             nv.NgaySinh,
                             GioiTinh = (bool)nv.GioiTinh ? "Nam" : "Nữ", // Hiển thị Nam/Nữ thay vì true/false
                             nv.DiaChi,
                             nv.DienThoai,
                             nv.MaChucVu
                         };
                dataChiTietTT.DataSource = ds.ToList();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (di == DialogResult.Yes)
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    string maNV = txtMaNV.Text;
                    NhanVien nv = (from n in db.NhanViens
                                   where n.MaNV == maNV
                                   select n).FirstOrDefault();
                    if (nv != null)
                    {
                        db.NhanViens.DeleteOnSubmit(nv);
                        db.SubmitChanges();
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HienThiDS(MaLopDuocChon);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhân viên cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LamMoi();
                txtMaNV.Focus();
            }
        }

        private void dataChiTietTT_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex == -1)
            {
                return;
            }

            DataGridViewRow row = dataChiTietTT.Rows[e.RowIndex];
            txtMaNV.Text = row.Cells[0].Value.ToString();
            txtHoTen.Text = row.Cells[1].Value.ToString();
            dateNgaySinh.Value = (DateTime)row.Cells[2].Value;
            if (row.Cells[3].Value.ToString() == "Nam")
            {
                radNam.Checked = true;
            }
            else
            {
                radNu.Checked = true;
            }
            txtDiaChi.Text = row.Cells[4].Value.ToString();
            txtDienThoai.Text = row.Cells[5].Value.ToString();
            txtChuVu.Text = row.Cells[6].Value.ToString();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaNV.Text;

            if(tuKhoa == "")
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using (CSDLDataContext db = new CSDLDataContext())
                {
                    var query = from nv in db.NhanViens
                                where nv.MaNV == tuKhoa
                                select nv;
                    dataChiTietTT.DataSource = query;
                }
            }
        }

        private void btnTiep_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn tiếp tục không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (di == DialogResult.Yes)
            {
                LamMoi();
                txtMaNV.Focus();
            }
        }
    }
}
