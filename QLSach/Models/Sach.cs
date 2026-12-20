using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.Models
{
    [Table("Sach")]
    public class Sach
    {
        [Key, StringLength(6)]
        public string MaSach { get; set; }

        [Required, StringLength(200)]
        public string TenSach { get; set; }

        public int NamXB { get; set; }

        public int MaLoai { get; set; }

        // Khóa ngoại liên kết sang bảng LoaiSach
        [ForeignKey("MaLoai")]
        public virtual LoaiSach LoaiSach { get; set; }
    }
}
