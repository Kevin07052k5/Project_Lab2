namespace QLSach
{
    partial class frmQuanLySach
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
            menuStrip1 = new MenuStrip();
            mnuThongKe = new ToolStripMenuItem();
            mnuThongKeSach = new ToolStripMenuItem();
            lblTieuDe = new Label();
            grpThongTinSach = new GroupBox();
            lblMaSach = new Label();
            txtMaSach = new TextBox();
            lblTenSach = new Label();
            txtTenSach = new TextBox();
            lblNamXB = new Label();
            txtNamXB = new TextBox();
            lblTheLoai = new Label();
            cmbTheLoai = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            dgvSach = new DataGridView();
            menuStrip1.SuspendLayout();
            grpThongTinSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuThongKe });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1051, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuThongKe
            // 
            mnuThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSach });
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new Size(84, 24);
            mnuThongKe.Text = "Thống kê";
            // 
            // mnuThongKeSach
            // 
            mnuThongKeSach.Name = "mnuThongKeSach";
            mnuThongKeSach.ShortcutKeys = Keys.Control | Keys.P;
            mnuThongKeSach.Size = new Size(303, 26);
            mnuThongKeSach.Text = "Thống kê sách theo năm";
            mnuThongKeSach.Click += mnuThongKeSach_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(14, 40);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1024, 56);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Quản Lý Thông Tin Sách";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinSach
            // 
            grpThongTinSach.Controls.Add(lblMaSach);
            grpThongTinSach.Controls.Add(txtMaSach);
            grpThongTinSach.Controls.Add(lblTenSach);
            grpThongTinSach.Controls.Add(txtTenSach);
            grpThongTinSach.Controls.Add(lblNamXB);
            grpThongTinSach.Controls.Add(txtNamXB);
            grpThongTinSach.Controls.Add(lblTheLoai);
            grpThongTinSach.Controls.Add(cmbTheLoai);
            grpThongTinSach.Location = new Point(18, 115);
            grpThongTinSach.Margin = new Padding(3, 4, 3, 4);
            grpThongTinSach.Name = "grpThongTinSach";
            grpThongTinSach.Padding = new Padding(3, 4, 3, 4);
            grpThongTinSach.Size = new Size(354, 300);
            grpThongTinSach.TabIndex = 2;
            grpThongTinSach.TabStop = false;
            grpThongTinSach.Text = "Thông tin sách";
            // 
            // lblMaSach
            // 
            lblMaSach.AutoSize = true;
            lblMaSach.Location = new Point(18, 48);
            lblMaSach.Name = "lblMaSach";
            lblMaSach.Size = new Size(66, 20);
            lblMaSach.TabIndex = 0;
            lblMaSach.Text = "Mã sách:";
            // 
            // txtMaSach
            // 
            txtMaSach.Location = new Point(109, 44);
            txtMaSach.Margin = new Padding(3, 4, 3, 4);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.Size = new Size(222, 27);
            txtMaSach.TabIndex = 1;
            // 
            // lblTenSach
            // 
            lblTenSach.AutoSize = true;
            lblTenSach.Location = new Point(18, 104);
            lblTenSach.Name = "lblTenSach";
            lblTenSach.Size = new Size(70, 20);
            lblTenSach.TabIndex = 2;
            lblTenSach.Text = "Tên Sách:";
            // 
            // txtTenSach
            // 
            txtTenSach.Location = new Point(109, 100);
            txtTenSach.Margin = new Padding(3, 4, 3, 4);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(222, 27);
            txtTenSach.TabIndex = 3;
            // 
            // lblNamXB
            // 
            lblNamXB.AutoSize = true;
            lblNamXB.Location = new Point(18, 160);
            lblNamXB.Name = "lblNamXB";
            lblNamXB.Size = new Size(66, 20);
            lblNamXB.TabIndex = 4;
            lblNamXB.Text = "Năm XB:";
            // 
            // txtNamXB
            // 
            txtNamXB.Location = new Point(109, 156);
            txtNamXB.Margin = new Padding(3, 4, 3, 4);
            txtNamXB.Name = "txtNamXB";
            txtNamXB.Size = new Size(222, 27);
            txtNamXB.TabIndex = 5;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Location = new Point(18, 216);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(65, 20);
            lblTheLoai.TabIndex = 6;
            lblTheLoai.Text = "Thể loại:";
            // 
            // cmbTheLoai
            // 
            cmbTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheLoai.FormattingEnabled = true;
            cmbTheLoai.Location = new Point(109, 212);
            cmbTheLoai.Margin = new Padding(3, 4, 3, 4);
            cmbTheLoai.Name = "cmbTheLoai";
            cmbTheLoai.Size = new Size(222, 28);
            cmbTheLoai.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(18, 440);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 45);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(143, 440);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(105, 45);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(267, 440);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 45);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(657, 123);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(73, 20);
            lblTimKiem.TabIndex = 6;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(737, 119);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã, tên hoặc năm XB...";
            txtTimKiem.Size = new Size(295, 27);
            txtTimKiem.TabIndex = 7;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvSach
            // 
            dgvSach.AllowUserToAddRows = false;
            dgvSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.Location = new Point(393, 163);
            dgvSach.Margin = new Padding(3, 4, 3, 4);
            dgvSach.MultiSelect = false;
            dgvSach.Name = "dgvSach";
            dgvSach.ReadOnly = true;
            dgvSach.RowHeadersWidth = 51;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.Size = new Size(640, 453);
            dgvSach.TabIndex = 8;
            dgvSach.CellClick += dgvSach_CellClick;
            // 
            // frmQuanLySach
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 640);
            Controls.Add(dgvSach);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(grpThongTinSach);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmQuanLySach";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sách";
            Load += frmQuanLySach_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTinSach.ResumeLayout(false);
            grpThongTinSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuThongKeSach;
        private Label lblTieuDe;
        private GroupBox grpThongTinSach;
        private Label lblMaSach;
        private TextBox txtMaSach;
        private Label lblTenSach;
        private TextBox txtTenSach;
        private Label lblNamXB;
        private TextBox txtNamXB;
        private Label lblTheLoai;
        private ComboBox cmbTheLoai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvSach;
    }
}
