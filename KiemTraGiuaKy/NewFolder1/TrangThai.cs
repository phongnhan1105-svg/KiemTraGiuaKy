using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KiemTraGiuaKy.NewFolder1
{
    [Table("TrangThai")]
    public partial class TrangThai
    {
        public TrangThai()
        {
            DiaPhuongs = new HashSet<DiaPhuong>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Khóa chính không tự tăng
        public int MaTT { get; set; }

        [Required]
        [StringLength(100)]
        public string TenTT { get; set; }

        public virtual ICollection<DiaPhuong> DiaPhuongs { get; set; }
    }
}
