namespace KTGIUAKY
{
    partial class Form2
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
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.dataGridViewBaoCao = new System.Windows.Forms.DataGridView();
            this.colMaDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoCaNhiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTinhHinh = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(405, 25);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(200, 28);
            this.cboTrangThai.TabIndex = 0;
            // 
            // btnXem
            // 
            this.btnXem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXem.Location = new System.Drawing.Point(625, 23);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(100, 32);
            this.btnXem.TabIndex = 1;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // dataGridViewBaoCao
            // 
            this.dataGridViewBaoCao.AllowUserToAddRows = false;
            this.dataGridViewBaoCao.AllowUserToDeleteRows = false;
            this.dataGridViewBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBaoCao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDP,
            this.colTenDP,
            this.colSoCaNhiem});
            this.dataGridViewBaoCao.Location = new System.Drawing.Point(50, 160);
            this.dataGridViewBaoCao.Name = "dataGridViewBaoCao";
            this.dataGridViewBaoCao.ReadOnly = true;
            this.dataGridViewBaoCao.RowHeadersWidth = 51;
            this.dataGridViewBaoCao.RowTemplate.Height = 24;
            this.dataGridViewBaoCao.Size = new System.Drawing.Size(700, 350);
            this.dataGridViewBaoCao.TabIndex = 2;
            // 
            // colMaDP
            // 
            this.colMaDP.HeaderText = "Mã ĐP";
            this.colMaDP.MinimumWidth = 6;
            this.colMaDP.Name = "colMaDP";
            this.colMaDP.ReadOnly = true;
            // 
            // colTenDP
            // 
            this.colTenDP.HeaderText = "Tên ĐP";
            this.colTenDP.MinimumWidth = 6;
            this.colTenDP.Name = "colTenDP";
            this.colTenDP.ReadOnly = true;
            // 
            // colSoCaNhiem
            // 
            this.colSoCaNhiem.HeaderText = "Số ca nhiễm";
            this.colSoCaNhiem.MinimumWidth = 6;
            this.colSoCaNhiem.Name = "colSoCaNhiem";
            this.colSoCaNhiem.ReadOnly = true;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.Location = new System.Drawing.Point(175, 80);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(454, 31);
            this.lblTieuDe.TabIndex = 3;
            this.lblTieuDe.Text = "Thông tin tình hình dịch bệnh";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTinhHinh
            // 
            this.lblTinhHinh.AutoSize = true;
            this.lblTinhHinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTinhHinh.Location = new System.Drawing.Point(245, 120);
            this.lblTinhHinh.Name = "lblTinhHinh";
            this.lblTinhHinh.Size = new System.Drawing.Size(314, 25);
            this.lblTinhHinh.TabIndex = 4;
            this.lblTinhHinh.Text = "tại các địa phương";
            this.lblTinhHinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(305, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Trạng thái";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTinhHinh);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.dataGridViewBaoCao);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.cboTrangThai);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trạng thái";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBaoCao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.DataGridView dataGridViewBaoCao;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTinhHinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoCaNhiem;
        private System.Windows.Forms.Label label1;
    }
}