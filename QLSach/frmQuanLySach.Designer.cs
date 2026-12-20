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
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuThongKe });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(920, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuThongKe
            // 
            mnuThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSach });
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new Size(68, 20);
            mnuThongKe.Text = "Thống kê";
            // 
            // mnuThongKeSach
            // 
            mnuThongKeSach.Name = "mnuThongKeSach";
            mnuThongKeSach.ShortcutKeys = Keys.Control | Keys.P;
            mnuThongKeSach.Size = new Size(242, 22);
            mnuThongKeSach.Text = "Thống kê sách theo năm";
            mnuThongKeSach.Click += mnuThongKeSach_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(12, 30);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(896, 42);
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
            grpThongTinSach.Location = new Point(16, 86);
            grpThongTinSach.Name = "grpThongTinSach";
            grpThongTinSach.Size = new Size(310, 225);
            grpThongTinSach.TabIndex = 2;
            grpThongTinSach.TabStop = false;
            grpThongTinSach.Text = "Thông tin sách";
            // 
            // lblMaSach
            // 
            lblMaSach.AutoSize = true;
            lblMaSach.Location = new Point(16, 36);
            lblMaSach.Name = "lblMaSach";
            lblMaSach.Size = new Size(54, 15);
            lblMaSach.TabIndex = 0;
            lblMaSach.Text = "Mã sách:";
            // 
            // txtMaSach
            // 
            txtMaSach.Location = new Point(95, 33);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.Size = new Size(195, 23);
            txtMaSach.TabIndex = 1;
            // 
            // lblTenSach
            // 
            lblTenSach.AutoSize = true;
            lblTenSach.Location = new Point(16, 78);
            lblTenSach.Name = "lblTenSach";
            lblTenSach.Size = new Size(57, 15);
            lblTenSach.TabIndex = 2;
            lblTenSach.Text = "Tên Sách:";
            // 
            // txtTenSach
            // 
            txtTenSach.Location = new Point(95, 75);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(195, 23);
            txtTenSach.TabIndex = 3;
            // 
            // lblNamXB
            // 
            lblNamXB.AutoSize = true;
            lblNamXB.Location = new Point(16, 120);
            lblNamXB.Name = "lblNamXB";
            lblNamXB.Size = new Size(53, 15);
            lblNamXB.TabIndex = 4;
            lblNamXB.Text = "Năm XB:";
            // 
            // txtNamXB
            // 
            txtNamXB.Location = new Point(95, 117);
            txtNamXB.Name = "txtNamXB";
            txtNamXB.Size = new Size(195, 23);
            txtNamXB.TabIndex = 5;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Location = new Point(16, 162);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(52, 15);
            lblTheLoai.TabIndex = 6;
            lblTheLoai.Text = "Thể loại:";
            // 
            // cmbTheLoai
            // 
            cmbTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheLoai.FormattingEnabled = true;
            cmbTheLoai.Location = new Point(95, 159);
            cmbTheLoai.Name = "cmbTheLoai";
            cmbTheLoai.Size = new Size(195, 23);
            cmbTheLoai.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(16, 330);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(92, 34);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(125, 330);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(92, 34);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(234, 330);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(92, 34);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(575, 92);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(59, 15);
            lblTimKiem.TabIndex = 6;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(645, 89);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã, tên hoặc năm XB...";
            txtTimKiem.Size = new Size(259, 23);
            txtTimKiem.TabIndex = 7;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvSach
            // 
            dgvSach.AllowUserToAddRows = false;
            dgvSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.Location = new Point(344, 122);
            dgvSach.MultiSelect = false;
            dgvSach.Name = "dgvSach";
            dgvSach.ReadOnly = true;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.Size = new Size(560, 340);
            dgvSach.TabIndex = 8;
            dgvSach.CellClick += dgvSach_CellClick;
            // 
            // frmQuanLySach
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 480);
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
