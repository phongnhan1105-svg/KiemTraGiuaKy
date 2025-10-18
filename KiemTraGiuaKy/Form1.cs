using KiemTraGiuaKy.NewFolder1;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace KiemTraGiuaKy
{
    public partial class Form1 : Form
    {
        Model1 db = new Model1();

        public Form1()
        {
            InitializeComponent();
        }

        // Khi Form chạy lên
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra kết nối có hoạt động không
                int count = db.TrangThais.Count();
                MessageBox.Show("Kết nối thành công! Có " + count + " trạng thái trong CSDL.");

                // Nếu kết nối OK thì load dữ liệu
                LoadTrangThai();
                LoadDiaPhuong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void LoadTrangThai()
        {
            var list = db.TrangThais.ToList();
            cboTrangThai.DataSource = list;
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
        }

        private void LoadDiaPhuong()
        {
            var list = from dp in db.DiaPhuongs
                       select new
                       {
                           dp.MaDP,
                           dp.TenDP,
                           dp.SoCaNhiemMoi,
                           TrangThai = dp.TrangThai.TenTT
                       };
            dgvDiaPhuong.DataSource = list.ToList();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                DiaPhuong dp = new DiaPhuong
                {
                    MaDP = txtMaDP.Text,
                    TenDP = txtTenDP.Text,
                    SoCaNhiemMoi = int.Parse(txtSoCaNhiemMoi.Text),
                    MaTT = (int)cboTrangThai.SelectedValue
                };
                db.DiaPhuongs.Add(dp);
                db.SaveChanges();
                MessageBox.Show("Thêm thành công!");
                LoadDiaPhuong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaDP.Text;
                DiaPhuong dp = db.DiaPhuongs.Find(ma);
                if (dp != null)
                {
                    dp.TenDP = txtTenDP.Text;
                    dp.SoCaNhiemMoi = int.Parse(txtSoCaNhiemMoi.Text);
                    dp.MaTT = (int)cboTrangThai.SelectedValue;
                    db.SaveChanges();
                    MessageBox.Show("Sửa thành công!");
                    LoadDiaPhuong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaDP.Text;
                DiaPhuong dp = db.DiaPhuongs.Find(ma);
                if (dp != null)
                {
                    db.DiaPhuongs.Remove(dp);
                    db.SaveChanges();
                    MessageBox.Show("Xóa thành công!");
                    LoadDiaPhuong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
                Application.Exit();
        }

        private void dgvDiaPhuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaDP.Text = dgvDiaPhuong.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTenDP.Text = dgvDiaPhuong.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtSoCaNhiemMoi.Text = dgvDiaPhuong.Rows[e.RowIndex].Cells[2].Value.ToString();
                cboTrangThai.Text = dgvDiaPhuong.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }
    }
}
