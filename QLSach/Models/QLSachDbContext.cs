using Microsoft.EntityFrameworkCore;

namespace QLSach.Models
{
    public class QLSachDbContext : DbContext
    {
        public DbSet<LoaiSach> LoaiSaches { get; set; }
        public DbSet<Sach> Saches { get; set; }

        // Cấu hình chuỗi kết nối SQL Server
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=QLSach;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        // Tạo dữ liệu mẫu ban đầu (Seed Data) khi chạy Update-Database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LoaiSach>().HasData(
                new LoaiSach { MaLoai = 1, TenLoai = "Khoa Học" },
                new LoaiSach { MaLoai = 2, TenLoai = "Đời sống" },
                new LoaiSach { MaLoai = 3, TenLoai = "Y học" }
            );

            modelBuilder.Entity<Sach>().HasData(
                new Sach { MaSach = "KH0001", TenSach = "Khám phá sự sống", NamXB = 2018, MaLoai = 1 },
                new Sach { MaSach = "KH0002", TenSach = "Hải dương học", NamXB = 2018, MaLoai = 1 },
                new Sach { MaSach = "YH0001", TenSach = "Chuẩn đoán và điều trị", NamXB = 2020, MaLoai = 3 },
                new Sach { MaSach = "YH0002", TenSach = "Dược Học Cổ Truyền", NamXB = 2019, MaLoai = 3 }
            );
        }
    }
}
