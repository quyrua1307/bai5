using Microsoft.EntityFrameworkCore;

namespace bai5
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
            await KhoiTaoDuLieuLop();
            await TaiDanhSach();
        }

        private async Task KhoiTaoDuLieuLop()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    await context.Database.EnsureCreatedAsync();

                    if (!await context.Classes.AnyAsync())
                    {
                        context.Classes.AddRange(
                            new Class { Name = "24DTH1" },
                            new Class { Name = "24DTH2" },
                            new Class { Name = "24DTH3" }
                        );
                        await context.SaveChangesAsync();
                    }

                    List<Class> danhSachLop = await context.Classes.ToListAsync();
                    cboLop.DataSource = danhSachLop;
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

        // ===== READ =====
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> danhSach = await context.Students
                        .Include(s => s.Class)
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = danhSach;
                    lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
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
            await TaiDanhSach();
        }

        // ===== Chọn dòng -> hiển thị lên ô nhập liệu =====
        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
                cboLop.SelectedValue = sv.ClassId;
            }
        }

        // ===== CREATE =====
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm không hợp lệ (phải từ 0 đến 10)!");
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

        // ===== UPDATE =====
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diemMoi) || diemMoi < 0 || diemMoi > 10)
            {
                MessageBox.Show("Điểm không hợp lệ (phải từ 0 đến 10)!");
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
                    Student? sv = await context.Students.FindAsync(svDangChon.Id);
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

        // ===== DELETE =====
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua != DialogResult.Yes) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(svDangChon.Id);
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

        // ===== LINQ to Entities: Lọc sinh viên đạt =====
        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> ketQua = await context.Students
                        .Include(s => s.Class)
                        .Where(sv => sv.Grade >= 5)
                        .OrderByDescending(sv => sv.Grade)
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
    }
}
