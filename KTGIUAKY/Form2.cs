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
    public partial class Form2 : Form
    {
        Model1 db = new Model1();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Load danh sách trạng thái vào ComboBox
            var danhSachTrangThai = db.TrangThais.ToList();
            cboTrangThai.DataSource = danhSachTrangThai;
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";

            // Chọn mặc định trạng thái đầu tiên nếu có
            if (cboTrangThai.Items.Count > 0)
            {
                cboTrangThai.SelectedIndex = 0;
                // Tự động load dữ liệu cho trạng thái đầu tiên
                LoadBaoCao();
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadBaoCao();
        }

        private void LoadBaoCao()
        {
            if (cboTrangThai.SelectedValue == null)
                return;

            // Xóa dữ liệu cũ
            dataGridViewBaoCao.Rows.Clear();

            // Lấy mã trạng thái được chọn
            int maTT = (int)cboTrangThai.SelectedValue;
            string tenTT = cboTrangThai.Text;

            // Cập nhật label hiển thị tình hình
            lblTinhHinh.Text = $"Tình hình: {tenTT}";

            // Lấy danh sách địa phương theo trạng thái
            var danhSach = db.DiaPhuongs
                .Where(dp => dp.MaTT == maTT)
                .OrderByDescending(dp => dp.SoCaNhiemMoi)
                .ToList();

            // Hiển thị dữ liệu lên DataGridView
            foreach (var dp in danhSach)
            {
                dataGridViewBaoCao.Rows.Add(dp.MaDP, dp.TenDP, dp.SoCaNhiemMoi);
            }

            // Hiển thị thông báo nếu không có dữ liệu
            if (danhSach.Count == 0)
            {
                MessageBox.Show($"Không có địa phương nào ở trạng thái '{tenTT}'",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
