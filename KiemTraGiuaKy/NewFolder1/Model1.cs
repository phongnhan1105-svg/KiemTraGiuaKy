using System.Data.Entity;

namespace KiemTraGiuaKy.NewFolder1
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model11")  // Ph?i trùng tên trong App.config
        {
        }

        public virtual DbSet<DiaPhuong> DiaPhuongs { get; set; }
        public virtual DbSet<TrangThai> TrangThais { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrangThai>()
                .HasMany(e => e.DiaPhuongs)
                .WithRequired(e => e.TrangThai)
                .WillCascadeOnDelete(false);
        }
    }
}
