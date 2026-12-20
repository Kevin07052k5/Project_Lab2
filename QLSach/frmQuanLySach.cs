using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QLSach.Models;

namespace QLSach
{
    public partial class frmQuanLySach : Form
    {
        public frmQuanLySach()
        {
            InitializeComponent();
        }

        // Sự kiện khi mở Form Quản Lý Sách
        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            try
            {
                LoadTheLoai();
                LoadDuLieu();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lấy danh sách loại sách đổ vào ComboBox
        private void LoadTheLoai()
        {
            using (var db = new QLSachDbContext())
            {
                var listLoai = db.LoaiSaches.ToList();
                cmbTheLoai.DataSource = listLoai;
                cmbTheLoai.DisplayMember = "TenLoai";
                cmbTheLoai.ValueMember = "MaLoai";
            }
        }

        // Lấy danh sách sách kèm tên thể loại đổ lên DataGridView
        private void LoadDuLieu()
        {
            using (var db = new QLSachDbContext())
            {
                var listSach = db.Saches
                    .Include(s => s.LoaiSach)
                    .Select(s => new
                    {
                        MaSach = s.MaSach,
                        TenSach = s.TenSach,
                        NamXB = s.NamXB,
                        TenLoai = s.LoaiSach.TenLoai
                    })
                    .ToList();

                dgvSach.DataSource = listSach;
                DoiTenCotTiengViet();
            }
        }

        // Đổi tiêu đề cột sang tiếng Việt
        private void DoiTenCotTiengViet()
        {
            if (dgvSach.Columns["MaSach"] != null)
                dgvSach.Columns["MaSach"].HeaderText = "Mã Sách";
            if (dgvSach.Columns["TenSach"] != null)
                dgvSach.Columns["TenSach"].HeaderText = "Tên Sách";
            if (dgvSach.Columns["NamXB"] != null)
                dgvSach.Columns["NamXB"].HeaderText = "Năm XB";
            if (dgvSach.Columns["TenLoai"] != null)
                dgvSach.Columns["TenLoai"].HeaderText = "Thể loại";
        }

        // Làm mới các ô nhập liệu về trạng thái ban đầu
        private void ResetForm()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            if (cmbTheLoai.Items.Count > 0)
            {
                cmbTheLoai.SelectedIndex = 0;
            }
            txtMaSach.Focus();
        }

        // Khi click vào 1 dòng trên DataGridView thì hiển thị ngược lại các ô nhập
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value?.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value?.ToString();
                txtNamXB.Text = row.Cells["NamXB"].Value?.ToString();

                string tenLoai = row.Cells["TenLoai"].Value?.ToString();
                if (!string.IsNullOrEmpty(tenLoai))
                {
                    int viTri = cmbTheLoai.FindStringExact(tenLoai);
                    if (viTri >= 0)
                    {
                        cmbTheLoai.SelectedIndex = viTri;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra dữ liệu hợp lệ trước khi Thêm hoặc Sửa
        private bool KiemTraDuLieu(out int namXB)
        {
            namXB = 0;

            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
                string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                string.IsNullOrWhiteSpace(txtNamXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMaSach.Text.Trim().Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 kí tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtNamXB.Text.Trim(), out namXB) || namXB <= 0 || namXB > DateTime.Now.Year)
            {
                MessageBox.Show("Năm xuất bản phải là số nguyên hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Xử lý nút Thêm sách mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu(out int namXB))
                    return;

                string maSach = txtMaSach.Text.Trim();

                using (var db = new QLSachDbContext())
                {
                    // Kiểm tra trùng mã sách
                    var sachTonTai = db.Saches.FirstOrDefault(s => s.MaSach == maSach);
                    if (sachTonTai != null)
                    {
                        MessageBox.Show("Mã sách đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Sach sach = new Sach
                    {
                        MaSach = maSach,
                        TenSach = txtTenSach.Text.Trim(),
                        NamXB = namXB,
                        MaLoai = (int)cmbTheLoai.SelectedValue
                    };

                    db.Saches.Add(sach);
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuLieu();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút Sửa thông tin sách
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu(out int namXB))
                    return;

                string maSach = txtMaSach.Text.Trim();

                using (var db = new QLSachDbContext())
                {
                    var sach = db.Saches.FirstOrDefault(s => s.MaSach == maSach);
                    if (sach == null)
                    {
                        MessageBox.Show("Sách cần sửa không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    sach.TenSach = txtTenSach.Text.Trim();
                    sach.NamXB = namXB;
                    sach.MaLoai = (int)cmbTheLoai.SelectedValue;

                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuLieu();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút Xóa sách
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maSach = txtMaSach.Text.Trim();

                using (var db = new QLSachDbContext())
                {
                    var sach = db.Saches.FirstOrDefault(s => s.MaSach == maSach);
                    if (sach == null)
                    {
                        MessageBox.Show("Sách cần xóa không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult ketQua = MessageBox.Show(
                        "Bạn có muốn xóa không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (ketQua == DialogResult.Yes)
                    {
                        db.Saches.Remove(sach);
                        db.SaveChanges();

                        MessageBox.Show("Xóa sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu();
                        ResetForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tìm kiếm trực tiếp theo Mã sách, Tên sách hoặc Năm xuất bản
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim().ToLower();

                if (string.IsNullOrEmpty(tuKhoa))
                {
                    LoadDuLieu();
                    return;
                }

                using (var db = new QLSachDbContext())
                {
                    var listSach = db.Saches
                        .Include(s => s.LoaiSach)
                        .ToList()
                        .Where(s => s.MaSach.ToLower().Contains(tuKhoa) ||
                                    s.TenSach.ToLower().Contains(tuKhoa) ||
                                    s.NamXB.ToString().Contains(tuKhoa))
                        .Select(s => new
                        {
                            MaSach = s.MaSach,
                            TenSach = s.TenSach,
                            NamXB = s.NamXB,
                            TenLoai = s.LoaiSach.TenLoai
                        })
                        .ToList();

                    dgvSach.DataSource = listSach;
                    DoiTenCotTiengViet();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mở Form Thống kê sách theo năm (phím tắt Ctrl + P)
        private void mnuThongKeSach_Click(object sender, EventArgs e)
        {
            frmThongKe frm = new frmThongKe();
            frm.ShowDialog();
        }
    }
}
