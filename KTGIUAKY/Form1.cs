using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KTGIUAKY.Models;

namespace KTGIUAKY
{
    public partial class Form1 : Form
    {
        Model1 db = new Model1();
        private bool sapXepTangDan = false; // Biến để theo dõi trạng thái sắp xếp

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDanhSachDiaPhuong();
            LoadTrangThai();
            ResetForm();
        }

        private void LoadDanhSachDiaPhuong()
        {
            dataGridView1.Rows.Clear();
            var danhSach = db.DiaPhuongs.ToList();
            foreach (var dp in danhSach)
            {
                dataGridView1.Rows.Add(dp.MaDP, dp.TenDP, dp.SoCaNhiemMoi, dp.TrangThai.TenTT);
            }
        }

        private void LoadTrangThai()
        {
            cboTrangThai.DataSource = db.TrangThais.ToList();
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
        }

        private void ResetForm()
        {
            txtMaDiaPhuong.Clear();
            txtTenDiaPhuong.Clear();
            txtSoCaNhiem.Clear();
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;
            txtMaDiaPhuong.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra bắt buộc nhập đầy đủ thông tin
            if (string.IsNullOrWhiteSpace(txtMaDiaPhuong.Text) ||
                string.IsNullOrWhiteSpace(txtTenDiaPhuong.Text) ||
                string.IsNullOrWhiteSpace(txtSoCaNhiem.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra Mã ĐP phải là 3 ký tự
            if (txtMaDiaPhuong.Text.Length != 3)
            {
                MessageBox.Show("Mã địa phương phải là 3 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDiaPhuong.Focus();
                return;
            }

            // Kiểm tra số ca nhiễm >= 0
            int soCaNhiem;
            if (!int.TryParse(txtSoCaNhiem.Text, out soCaNhiem) || soCaNhiem < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên >= 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoCaNhiem.Focus();
                return;
            }

            // Kiểm tra mã địa phương đã tồn tại chưa
            var existing = db.DiaPhuongs.Find(txtMaDiaPhuong.Text);
            if (existing != null)
            {
                MessageBox.Show("Mã địa phương đã tồn tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDiaPhuong.Focus();
                return;
            }

            try
            {
                // Thêm thông tin vào CSDL
                DiaPhuong dp = new DiaPhuong
                {
                    MaDP = txtMaDiaPhuong.Text,
                    TenDP = txtTenDiaPhuong.Text,
                    SoCaNhiemMoi = soCaNhiem,
                    MaTT = (int)cboTrangThai.SelectedValue
                };

                db.DiaPhuongs.Add(dp);
                db.SaveChanges();

                MessageBox.Show("Thêm mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cập nhật lại DataGridView
                LoadDanhSachDiaPhuong();

                // Xóa các giá trị đã nhập
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // Kiểm tra bắt buộc nhập mã địa phương
            if (string.IsNullOrWhiteSpace(txtMaDiaPhuong.Text))
            {
                MessageBox.Show("Vui lòng nhập mã địa phương cần cập nhật!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tìm địa phương trong CSDL
            var dp = db.DiaPhuongs.Find(txtMaDiaPhuong.Text);

            // Nếu không tồn tại
            if (dp == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra các trường khác
            if (string.IsNullOrWhiteSpace(txtTenDiaPhuong.Text) ||
                string.IsNullOrWhiteSpace(txtSoCaNhiem.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra số ca nhiễm >= 0
            int soCaNhiem;
            if (!int.TryParse(txtSoCaNhiem.Text, out soCaNhiem) || soCaNhiem < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên >= 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoCaNhiem.Focus();
                return;
            }

            // Kiểm tra sự thay đổi trạng thái
            int maTTMoi = (int)cboTrangThai.SelectedValue;
            if (dp.MaTT != maTTMoi)
            {
                string trangThaiCu = dp.TrangThai.TenTT;
                string trangThaiMoi = db.TrangThais.Find(maTTMoi).TenTT;

                DialogResult result = MessageBox.Show(
                    $"Địa phương có sự thay đổi từ {trangThaiCu} -> {trangThaiMoi}?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }
            }

            try
            {
                // Cập nhật thông tin
                dp.TenDP = txtTenDiaPhuong.Text;
                dp.SoCaNhiemMoi = soCaNhiem;
                dp.MaTT = maTTMoi;

                db.SaveChanges();

                MessageBox.Show("Cập nhật thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cập nhật lại DataGridView
                LoadDanhSachDiaPhuong();

                // Xóa các giá trị đã nhập
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

                private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
                {
                    if (e.RowIndex >= 0)
                    {
                        DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                        txtMaDiaPhuong.Text = row.Cells[0].Value?.ToString();
                        txtTenDiaPhuong.Text = row.Cells[1].Value?.ToString();
                        txtSoCaNhiem.Text = row.Cells[2].Value?.ToString();

                        // Chọn trạng thái tương ứng
                        string tenTT = row.Cells[3].Value?.ToString();
                        var tt = db.TrangThais.FirstOrDefault(t => t.TenTT == tenTT);
                        if (tt != null)
                        {
                            cboTrangThai.SelectedValue = tt.MaTT;
                        }
                    }
                }

                private void menuSapXep_Click(object sender, EventArgs e)
                {
                    dataGridView1.Rows.Clear();

                    // Lấy danh sách và sắp xếp
                    var danhSach = sapXepTangDan 
                        ? db.DiaPhuongs.OrderBy(dp => dp.SoCaNhiemMoi).ToList()
                        : db.DiaPhuongs.OrderByDescending(dp => dp.SoCaNhiemMoi).ToList();

                    // Hiển thị lên DataGridView
                    foreach (var dp in danhSach)
                    {
                        dataGridView1.Rows.Add(dp.MaDP, dp.TenDP, dp.SoCaNhiemMoi, dp.TrangThai.TenTT);
                    }

                    // Đảo trạng thái sắp xếp cho lần click tiếp theo
                    sapXepTangDan = !sapXepTangDan;
                }

                private void menuDiaPhuongNguyHiem_Click(object sender, EventArgs e)
                {
                    dataGridView1.Rows.Clear();

                    // Lấy các địa phương không ở trạng thái "Bình thường"
                    var danhSachNguyHiem = db.DiaPhuongs
                        .Where(dp => dp.TrangThai.TenTT != "Bình thường")
                        .ToList();

                    // Hiển thị lên DataGridView
                    foreach (var dp in danhSachNguyHiem)
                    {
                        dataGridView1.Rows.Add(dp.MaDP, dp.TenDP, dp.SoCaNhiemMoi, dp.TrangThai.TenTT);
                    }

                    // Thông báo số lượng
                    MessageBox.Show($"Có {danhSachNguyHiem.Count} địa phương nhóm nguy cơ", 
                        "Thông tin", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Information);
                }

                private void menuXuatBaoCao_Click(object sender, EventArgs e)
                {
                    // Mở Form2 để hiển thị báo cáo
                    Form2 formBaoCao = new Form2();
                    formBaoCao.ShowDialog();
                }
            }
        }
