using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QLSach.Models;

namespace QLSach
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }

        // Sự kiện khi mở Form Thống Kê: sắp xếp giảm dần theo Năm XB kèm Tên Loại
        private void frmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new QLSachDbContext())
                {
                    var listSach = db.Saches
                        .Include(s => s.LoaiSach)
                        .OrderByDescending(s => s.NamXB)
                        .Select(s => new
                        {
                            NamXB = s.NamXB,
                            MaSach = s.MaSach,
                            TenSach = s.TenSach,
                            TenLoai = s.LoaiSach.TenLoai
                        })
                        .ToList();

                    dgvThongKe.DataSource = listSach;

                    if (dgvThongKe.Columns["NamXB"] != null)
                        dgvThongKe.Columns["NamXB"].HeaderText = "Năm XB";
                    if (dgvThongKe.Columns["MaSach"] != null)
                        dgvThongKe.Columns["MaSach"].HeaderText = "Mã Sách";
                    if (dgvThongKe.Columns["TenSach"] != null)
                        dgvThongKe.Columns["TenSach"].HeaderText = "Tên Sách";
                    if (dgvThongKe.Columns["TenLoai"] != null)
                        dgvThongKe.Columns["TenLoai"].HeaderText = "Thể loại";

                    lblTongSoSach.Text = "Tổng số sách: " + listSach.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút quay lại Form Quản Lý Sách
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
