using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.Models
{
    [Table("LoaiSach")]
    public class LoaiSach
    {
        [Key]
        public int MaLoai { get; set; }

        [Required, StringLength(50)]
        public string TenLoai { get; set; }

        public virtual ICollection<Sach> Saches { get; set; }
    }
}
