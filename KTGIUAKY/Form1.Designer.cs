namespace KTGIUAKY
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.txtSoCaNhiem = new System.Windows.Forms.TextBox();
            this.txtTenDiaPhuong = new System.Windows.Forms.TextBox();
            this.txtMaDiaPhuong = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colMDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaNhiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSapXep = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDiaPhuongNguyHiem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuXuatBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnCapNhat);
            this.groupBox1.Controls.Add(this.btnThem);
            this.groupBox1.Controls.Add(this.cboTrangThai);
            this.groupBox1.Controls.Add(this.txtSoCaNhiem);
            this.groupBox1.Controls.Add(this.txtTenDiaPhuong);
            this.groupBox1.Controls.Add(this.txtMaDiaPhuong);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(16, 102);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(347, 345);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin địa phương";
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Location = new System.Drawing.Point(227, 295);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(100, 28);
            this.btnCapNhat.TabIndex = 9;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(107, 295);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 28);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(133, 234);
            this.cboTrangThai.Margin = new System.Windows.Forms.Padding(4);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(192, 24);
            this.cboTrangThai.TabIndex = 7;
            // 
            // txtSoCaNhiem
            // 
            this.txtSoCaNhiem.Location = new System.Drawing.Point(133, 185);
            this.txtSoCaNhiem.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoCaNhiem.Name = "txtSoCaNhiem";
            this.txtSoCaNhiem.Size = new System.Drawing.Size(105, 22);
            this.txtSoCaNhiem.TabIndex = 6;
            // 
            // txtTenDiaPhuong
            // 
            this.txtTenDiaPhuong.Location = new System.Drawing.Point(133, 135);
            this.txtTenDiaPhuong.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenDiaPhuong.Name = "txtTenDiaPhuong";
            this.txtTenDiaPhuong.Size = new System.Drawing.Size(192, 22);
            this.txtTenDiaPhuong.TabIndex = 5;
            // 
            // txtMaDiaPhuong
            // 
            this.txtMaDiaPhuong.Location = new System.Drawing.Point(133, 86);
            this.txtMaDiaPhuong.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaDiaPhuong.Name = "txtMaDiaPhuong";
            this.txtMaDiaPhuong.Size = new System.Drawing.Size(105, 22);
            this.txtMaDiaPhuong.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 238);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Trạng Thái";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 188);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số ca nhiễm mới";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 139);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên Địa Phương";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 90);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã Địa Phương";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Blue;
            this.lblTitle.Location = new System.Drawing.Point(366, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(397, 39);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Tình hình dịch Covid 19";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMDP,
            this.colTenDP,
            this.colCaNhiem,
            this.colTrangThai});
            this.dataGridView1.Location = new System.Drawing.Point(373, 53);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(679, 345);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // colMDP
            // 
            this.colMDP.HeaderText = "MDP";
            this.colMDP.MinimumWidth = 6;
            this.colMDP.Name = "colMDP";
            this.colMDP.Width = 60;
            // 
            // colTenDP
            // 
            this.colTenDP.HeaderText = "Tên ĐP";
            this.colTenDP.MinimumWidth = 6;
            this.colTenDP.Name = "colTenDP";
            this.colTenDP.Width = 120;
            // 
            // colCaNhiem
            // 
            this.colCaNhiem.HeaderText = "Ca nhiễm";
            this.colCaNhiem.MinimumWidth = 6;
            this.colCaNhiem.Name = "colCaNhiem";
            this.colCaNhiem.Width = 80;
            // 
            // colTrangThai
            // 
            this.colTrangThai.HeaderText = "Trạng Thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Width = 200;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuChucNang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1079, 28);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuChucNang
            // 
            this.menuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSapXep,
            this.menuDiaPhuongNguyHiem,
            this.menuXuatBaoCao});
            this.menuChucNang.Name = "menuChucNang";
            this.menuChucNang.Size = new System.Drawing.Size(93, 24);
            this.menuChucNang.Text = "Chức năng";
            // 
            // menuSapXep
            // 
            this.menuSapXep.Name = "menuSapXep";
            this.menuSapXep.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuSapXep.Size = new System.Drawing.Size(320, 26);
            this.menuSapXep.Text = "Sắp xếp theo số ca nhiễm";
            this.menuSapXep.Click += new System.EventHandler(this.menuSapXep_Click);
            // 
            // menuDiaPhuongNguyHiem
            // 
            this.menuDiaPhuongNguyHiem.Name = "menuDiaPhuongNguyHiem";
            this.menuDiaPhuongNguyHiem.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.menuDiaPhuongNguyHiem.Size = new System.Drawing.Size(320, 26);
            this.menuDiaPhuongNguyHiem.Text = "Các địa phương nhóm nguy cơ";
            this.menuDiaPhuongNguyHiem.Click += new System.EventHandler(this.menuDiaPhuongNguyHiem_Click);
            // 
            // menuXuatBaoCao
            // 
            this.menuXuatBaoCao.Name = "menuXuatBaoCao";
            this.menuXuatBaoCao.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.menuXuatBaoCao.Size = new System.Drawing.Size(320, 26);
            this.menuXuatBaoCao.Text = "Xuất Báo cáo";
            this.menuXuatBaoCao.Click += new System.EventHandler(this.menuXuatBaoCao_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 470);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Thông tin địa phương";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

                #endregion

                private System.Windows.Forms.GroupBox groupBox1;
                private System.Windows.Forms.Button btnCapNhat;
                private System.Windows.Forms.Button btnThem;
                private System.Windows.Forms.ComboBox cboTrangThai;
                private System.Windows.Forms.TextBox txtSoCaNhiem;
                private System.Windows.Forms.TextBox txtTenDiaPhuong;
                private System.Windows.Forms.TextBox txtMaDiaPhuong;
                private System.Windows.Forms.Label label4;
                private System.Windows.Forms.Label label3;
                private System.Windows.Forms.Label label2;
                private System.Windows.Forms.Label label1;
                private System.Windows.Forms.Label lblTitle;
                private System.Windows.Forms.DataGridView dataGridView1;
                private System.Windows.Forms.DataGridViewTextBoxColumn colMDP;
                private System.Windows.Forms.DataGridViewTextBoxColumn colTenDP;
                private System.Windows.Forms.DataGridViewTextBoxColumn colCaNhiem;
                private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
                private System.Windows.Forms.MenuStrip menuStrip1;
                private System.Windows.Forms.ToolStripMenuItem menuChucNang;
                private System.Windows.Forms.ToolStripMenuItem menuSapXep;
                private System.Windows.Forms.ToolStripMenuItem menuDiaPhuongNguyHiem;
                private System.Windows.Forms.ToolStripMenuItem menuXuatBaoCao;
            }
        }

