
using Microsoft.EntityFrameworkCore;
namespace EFCore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Đang tải dữ liệu...";
            await TaiDanhSachLop();
            await TaiDanhSach();
        }
        private async Task TaiDanhSachLop()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Class> dsLop = await context.Classes.ToListAsync();
                    cboLop.DataSource = dsLop;
                    cboLop.DisplayMember = "Name";
                    cboLop.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi tải lớp: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var danhSach = await context.Students.Include(sv => sv.Class).Select(sv => new
                    {
                        sv.Id,
                        sv.FullName,
                        sv.Grade,
                        sv.ClassId,
                        Lop = sv.Class != null ? sv.Class.Name : ""
                    }).ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = danhSach;
                    lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên";
                    lblTrangThai.ForeColor = Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            if (cboLop.SelectedValue is not int classId)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    context.Students.Add(new Student
                    {
                        FullName = txtHoTen.Text.Trim(),
                        Grade = diem,
                        ClassId = classId
                    });
                    await context.SaveChangesAsync();
                }

                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.Cells["Id"].Value is not int id)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            if (cboLop.SelectedValue is not int classId)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(id);
                    if (sv != null)
                    {
                        sv.FullName = txtHoTen.Text.Trim();
                        sv.Grade = diemMoi;
                        sv.ClassId = classId;
                        await context.SaveChangesAsync();
                    }
                }

                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.Cells["Id"].Value is not int id)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }

            string hoTen = dgvSinhVien.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{hoTen}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(id);
                    if (sv != null)
                    {
                        context.Students.Remove(sv);
                        await context.SaveChangesAsync();
                    }
                }

                lblTrangThai.Text = "Đã xóa sinh viên!";
                lblTrangThai.ForeColor = Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var ketQua = await context.Students
                        .Include(sv => sv.Class)
                        .Where(sv => sv.Grade >= 5)
                        .OrderByDescending(sv => sv.Grade)
                        .Select(sv => new
                        {
                            sv.Id,
                            sv.FullName,
                            sv.Grade,
                            sv.ClassId,
                            Lop = sv.Class != null ? sv.Class.Name : ""
                        })
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ketQua;
                    lblTrangThai.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                    lblTrangThai.ForeColor = Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSachLop();
            await TaiDanhSach();

        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow != null)
            {
                txtHoTen.Text = dgvSinhVien.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
                txtDiem.Text = dgvSinhVien.CurrentRow.Cells["Grade"].Value?.ToString() ?? "";
                if (dgvSinhVien.CurrentRow.Cells["ClassId"].Value is int classId)
                {
                    cboLop.SelectedValue = classId;
                }
            }
        }
    }
}

