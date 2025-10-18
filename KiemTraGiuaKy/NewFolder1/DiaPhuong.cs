using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KiemTraGiuaKy.NewFolder1
{
    [Table("DiaPhuong")]
    public partial class DiaPhuong
    {
        [Key]
        [StringLength(10)]
        public string MaDP { get; set; }

        [Required]
        [StringLength(100)]
        public string TenDP { get; set; }

        public int SoCaNhiemMoi { get; set; }

        [ForeignKey("TrangThai")]
        public int MaTT { get; set; }

        public virtual TrangThai TrangThai { get; set; }
    }
}
