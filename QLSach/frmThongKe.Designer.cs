namespace QLSach
{
    partial class frmThongKe
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            dgvThongKe = new DataGridView();
            lblTongSoSach = new Label();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(12, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(696, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Thống kê sách theo năm";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvThongKe
            // 
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThongKe.Location = new Point(16, 64);
            dgvThongKe.MultiSelect = false;
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(688, 305);
            dgvThongKe.TabIndex = 1;
            // 
            // lblTongSoSach
            // 
            lblTongSoSach.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongSoSach.AutoSize = true;
            lblTongSoSach.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTongSoSach.Location = new Point(16, 388);
            lblTongSoSach.Name = "lblTongSoSach";
            lblTongSoSach.Size = new Size(106, 17);
            lblTongSoSach.TabIndex = 2;
            lblTongSoSach.Text = "Tổng số sách: 0";
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Location = new Point(604, 380);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 34);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 430);
            Controls.Add(btnBack);
            Controls.Add(lblTongSoSach);
            Controls.Add(dgvThongKe);
            Controls.Add(lblTieuDe);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";
            Load += frmThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private DataGridView dgvThongKe;
        private Label lblTongSoSach;
        private Button btnBack;
    }
}
