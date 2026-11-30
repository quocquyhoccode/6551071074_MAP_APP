namespace HotelManagement.ThongKe
{
    partial class FormThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTopFilter = new System.Windows.Forms.Panel();
            lblTuNgay = new System.Windows.Forms.Label();
            dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            lblDenNgay = new System.Windows.Forms.Label();
            dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            btnXemThongKe = new System.Windows.Forms.Button();
            tlpMain = new System.Windows.Forms.TableLayoutPanel();
            tlpKpiCards = new System.Windows.Forms.TableLayoutPanel();
            pnlKpiDoanhThuPhong = new System.Windows.Forms.Panel();
            pbDoanhThuPhong = new System.Windows.Forms.PictureBox();
            lblTitleDoanhThuPhong = new System.Windows.Forms.Label();
            lblDoanhThuPhong = new System.Windows.Forms.Label();
            pnlKpiDoanhThuDichVu = new System.Windows.Forms.Panel();
            pbDoanhThuDichVu = new System.Windows.Forms.PictureBox();
            lblTitleDoanhThuDichVu = new System.Windows.Forms.Label();
            lblDoanhThuDichVu = new System.Windows.Forms.Label();
            pnlKpiSoPhongDat = new System.Windows.Forms.Panel();
            pbSoPhongDat = new System.Windows.Forms.PictureBox();
            lblTitleSoPhongDat = new System.Windows.Forms.Label();
            lblSoPhongDat = new System.Windows.Forms.Label();
            tlpBody = new System.Windows.Forms.TableLayoutPanel();
            tlpLeftColumn = new System.Windows.Forms.TableLayoutPanel();
            tlpTopRankings = new System.Windows.Forms.TableLayoutPanel();
            pnlTop1 = new System.Windows.Forms.Panel();
            pbTop1 = new System.Windows.Forms.PictureBox();
            lblTop1Title = new System.Windows.Forms.Label();
            lblTopDoanhThuPhong = new System.Windows.Forms.Label();
            pnlTop2 = new System.Windows.Forms.Panel();
            pbTop2 = new System.Windows.Forms.PictureBox();
            lblTop2Title = new System.Windows.Forms.Label();
            lblTopPhongDat = new System.Windows.Forms.Label();
            pnlTop3 = new System.Windows.Forms.Panel();
            pbTop3 = new System.Windows.Forms.PictureBox();
            lblTop3Title = new System.Windows.Forms.Label();
            lblTopDichVu = new System.Windows.Forms.Label();
            pnlCardPie = new System.Windows.Forms.Panel();
            lblTitlePie = new System.Windows.Forms.Label();
            pnlBieuDoTron = new System.Windows.Forms.Panel();
            tlpRightColumn = new System.Windows.Forms.TableLayoutPanel();
            pnlCardBarDoanhThu = new System.Windows.Forms.Panel();
            lblTitleBarDoanhThu = new System.Windows.Forms.Label();
            pnlBieuDoDoanhThuPhong = new System.Windows.Forms.Panel();
            pnlCardBarSoPhong = new System.Windows.Forms.Panel();
            lblTitleBarSoPhong = new System.Windows.Forms.Label();
            pnlBieuDoSoPhongDat = new System.Windows.Forms.Panel();

            pnlTopFilter.SuspendLayout();
            tlpMain.SuspendLayout();
            tlpKpiCards.SuspendLayout();
            pnlKpiDoanhThuPhong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbDoanhThuPhong).BeginInit();
            pnlKpiDoanhThuDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbDoanhThuDichVu).BeginInit();
            pnlKpiSoPhongDat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbSoPhongDat).BeginInit();
            tlpBody.SuspendLayout();
            tlpLeftColumn.SuspendLayout();
            tlpTopRankings.SuspendLayout();
            pnlTop1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbTop1).BeginInit();
            pnlTop2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbTop2).BeginInit();
            pnlTop3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbTop3).BeginInit();
            pnlCardPie.SuspendLayout();
            tlpRightColumn.SuspendLayout();
            pnlCardBarDoanhThu.SuspendLayout();
            pnlCardBarSoPhong.SuspendLayout();
            SuspendLayout();

            // 
            // pnlTopFilter
            // 
            pnlTopFilter.BackColor = System.Drawing.Color.White;
            pnlTopFilter.Controls.Add(lblTuNgay);
            pnlTopFilter.Controls.Add(dtpTuNgay);
            pnlTopFilter.Controls.Add(lblDenNgay);
            pnlTopFilter.Controls.Add(dtpDenNgay);
            pnlTopFilter.Controls.Add(btnXemThongKe);
            pnlTopFilter.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTopFilter.Location = new System.Drawing.Point(0, 0);
            pnlTopFilter.Name = "pnlTopFilter";
            pnlTopFilter.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            pnlTopFilter.Size = new System.Drawing.Size(1020, 54);
            pnlTopFilter.TabIndex = 0;

            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTuNgay.Location = new System.Drawing.Point(16, 17);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new System.Drawing.Size(65, 19);
            lblTuNgay.TabIndex = 0;
            lblTuNgay.Text = "Từ ngày:";

            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new System.Drawing.Point(92, 13);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new System.Drawing.Size(150, 25);
            dtpTuNgay.TabIndex = 1;

            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblDenNgay.Location = new System.Drawing.Point(268, 17);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new System.Drawing.Size(75, 19);
            lblDenNgay.TabIndex = 2;
            lblDenNgay.Text = "Đến ngày:";

            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new System.Drawing.Point(354, 13);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new System.Drawing.Size(150, 25);
            dtpDenNgay.TabIndex = 3;

            // 
            // btnXemThongKe
            // 
            btnXemThongKe.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            btnXemThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            btnXemThongKe.FlatAppearance.BorderSize = 0;
            btnXemThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnXemThongKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnXemThongKe.ForeColor = System.Drawing.Color.White;
            btnXemThongKe.Location = new System.Drawing.Point(530, 10);
            btnXemThongKe.Name = "btnXemThongKe";
            btnXemThongKe.Size = new System.Drawing.Size(145, 32);
            btnXemThongKe.TabIndex = 4;
            btnXemThongKe.Text = "Xem thống kê";
            btnXemThongKe.UseVisualStyleBackColor = false;
            btnXemThongKe.Click += btnXemThongKe_Click;

            // 
            // tlpMain
            // 
            tlpMain.BackColor = System.Drawing.Color.FromArgb(242, 245, 249);
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpKpiCards, 0, 0);
            tlpMain.Controls.Add(tlpBody, 0, 1);
            tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpMain.Location = new System.Drawing.Point(0, 54);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new System.Windows.Forms.Padding(12, 10, 12, 12);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpMain.Size = new System.Drawing.Size(1020, 626);
            tlpMain.TabIndex = 1;

            // 
            // tlpKpiCards
            // 
            tlpKpiCards.ColumnCount = 3;
            tlpKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tlpKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tlpKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            tlpKpiCards.Controls.Add(pnlKpiDoanhThuPhong, 0, 0);
            tlpKpiCards.Controls.Add(pnlKpiDoanhThuDichVu, 1, 0);
            tlpKpiCards.Controls.Add(pnlKpiSoPhongDat, 2, 0);
            tlpKpiCards.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpKpiCards.Location = new System.Drawing.Point(12, 10);
            tlpKpiCards.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            tlpKpiCards.Name = "tlpKpiCards";
            tlpKpiCards.RowCount = 1;
            tlpKpiCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpKpiCards.Size = new System.Drawing.Size(996, 94);
            tlpKpiCards.TabIndex = 0;

            // 
            // pnlKpiDoanhThuPhong
            // 
            pnlKpiDoanhThuPhong.BackColor = System.Drawing.Color.FromArgb(231, 96, 86);
            pnlKpiDoanhThuPhong.Controls.Add(pbDoanhThuPhong);
            pnlKpiDoanhThuPhong.Controls.Add(lblTitleDoanhThuPhong);
            pnlKpiDoanhThuPhong.Controls.Add(lblDoanhThuPhong);
            pnlKpiDoanhThuPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlKpiDoanhThuPhong.Location = new System.Drawing.Point(0, 0);
            pnlKpiDoanhThuPhong.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            pnlKpiDoanhThuPhong.Name = "pnlKpiDoanhThuPhong";
            pnlKpiDoanhThuPhong.Size = new System.Drawing.Size(324, 94);
            pnlKpiDoanhThuPhong.TabIndex = 0;

            // 
            // pbDoanhThuPhong
            // 
            pbDoanhThuPhong.Image = Properties.Resources.DoanhThuThue;
            pbDoanhThuPhong.Location = new System.Drawing.Point(16, 20);
            pbDoanhThuPhong.Name = "pbDoanhThuPhong";
            pbDoanhThuPhong.Size = new System.Drawing.Size(52, 52);
            pbDoanhThuPhong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbDoanhThuPhong.TabIndex = 0;
            pbDoanhThuPhong.TabStop = false;

            // 
            // lblTitleDoanhThuPhong
            // 
            lblTitleDoanhThuPhong.AutoSize = true;
            lblTitleDoanhThuPhong.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitleDoanhThuPhong.ForeColor = System.Drawing.Color.White;
            lblTitleDoanhThuPhong.Location = new System.Drawing.Point(82, 16);
            lblTitleDoanhThuPhong.Name = "lblTitleDoanhThuPhong";
            lblTitleDoanhThuPhong.Size = new System.Drawing.Size(166, 19);
            lblTitleDoanhThuPhong.TabIndex = 1;
            lblTitleDoanhThuPhong.Text = "Doanh thu thuê phòng";

            // 
            // lblDoanhThuPhong
            // 
            lblDoanhThuPhong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblDoanhThuPhong.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblDoanhThuPhong.ForeColor = System.Drawing.Color.White;
            lblDoanhThuPhong.Location = new System.Drawing.Point(82, 42);
            lblDoanhThuPhong.Name = "lblDoanhThuPhong";
            lblDoanhThuPhong.Size = new System.Drawing.Size(230, 32);
            lblDoanhThuPhong.TabIndex = 2;
            lblDoanhThuPhong.Text = "0 VND";

            // 
            // pnlKpiDoanhThuDichVu
            // 
            pnlKpiDoanhThuDichVu.BackColor = System.Drawing.Color.FromArgb(245, 176, 45);
            pnlKpiDoanhThuDichVu.Controls.Add(pbDoanhThuDichVu);
            pnlKpiDoanhThuDichVu.Controls.Add(lblTitleDoanhThuDichVu);
            pnlKpiDoanhThuDichVu.Controls.Add(lblDoanhThuDichVu);
            pnlKpiDoanhThuDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlKpiDoanhThuDichVu.Location = new System.Drawing.Point(336, 0);
            pnlKpiDoanhThuDichVu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            pnlKpiDoanhThuDichVu.Name = "pnlKpiDoanhThuDichVu";
            pnlKpiDoanhThuDichVu.Size = new System.Drawing.Size(324, 94);
            pnlKpiDoanhThuDichVu.TabIndex = 1;

            // 
            // pbDoanhThuDichVu
            // 
            pbDoanhThuDichVu.Image = Properties.Resources.DoanhThu;
            pbDoanhThuDichVu.Location = new System.Drawing.Point(16, 20);
            pbDoanhThuDichVu.Name = "pbDoanhThuDichVu";
            pbDoanhThuDichVu.Size = new System.Drawing.Size(52, 52);
            pbDoanhThuDichVu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbDoanhThuDichVu.TabIndex = 0;
            pbDoanhThuDichVu.TabStop = false;

            // 
            // lblTitleDoanhThuDichVu
            // 
            lblTitleDoanhThuDichVu.AutoSize = true;
            lblTitleDoanhThuDichVu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitleDoanhThuDichVu.ForeColor = System.Drawing.Color.White;
            lblTitleDoanhThuDichVu.Location = new System.Drawing.Point(82, 16);
            lblTitleDoanhThuDichVu.Name = "lblTitleDoanhThuDichVu";
            lblTitleDoanhThuDichVu.Size = new System.Drawing.Size(141, 19);
            lblTitleDoanhThuDichVu.TabIndex = 1;
            lblTitleDoanhThuDichVu.Text = "Doanh thu dịch vụ";

            // 
            // lblDoanhThuDichVu
            // 
            lblDoanhThuDichVu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblDoanhThuDichVu.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblDoanhThuDichVu.ForeColor = System.Drawing.Color.White;
            lblDoanhThuDichVu.Location = new System.Drawing.Point(82, 42);
            lblDoanhThuDichVu.Name = "lblDoanhThuDichVu";
            lblDoanhThuDichVu.Size = new System.Drawing.Size(230, 32);
            lblDoanhThuDichVu.TabIndex = 2;
            lblDoanhThuDichVu.Text = "0 VND";

            // 
            // pnlKpiSoPhongDat
            // 
            pnlKpiSoPhongDat.BackColor = System.Drawing.Color.FromArgb(46, 174, 111);
            pnlKpiSoPhongDat.Controls.Add(pbSoPhongDat);
            pnlKpiSoPhongDat.Controls.Add(lblTitleSoPhongDat);
            pnlKpiSoPhongDat.Controls.Add(lblSoPhongDat);
            pnlKpiSoPhongDat.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlKpiSoPhongDat.Location = new System.Drawing.Point(672, 0);
            pnlKpiSoPhongDat.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            pnlKpiSoPhongDat.Name = "pnlKpiSoPhongDat";
            pnlKpiSoPhongDat.Size = new System.Drawing.Size(324, 94);
            pnlKpiSoPhongDat.TabIndex = 2;

            // 
            // pbSoPhongDat
            // 
            pbSoPhongDat.Image = Properties.Resources.SoPhongDat;
            pbSoPhongDat.Location = new System.Drawing.Point(16, 20);
            pbSoPhongDat.Name = "pbSoPhongDat";
            pbSoPhongDat.Size = new System.Drawing.Size(52, 52);
            pbSoPhongDat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbSoPhongDat.TabIndex = 0;
            pbSoPhongDat.TabStop = false;

            // 
            // lblTitleSoPhongDat
            // 
            lblTitleSoPhongDat.AutoSize = true;
            lblTitleSoPhongDat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitleSoPhongDat.ForeColor = System.Drawing.Color.White;
            lblTitleSoPhongDat.Location = new System.Drawing.Point(82, 16);
            lblTitleSoPhongDat.Name = "lblTitleSoPhongDat";
            lblTitleSoPhongDat.Size = new System.Drawing.Size(102, 19);
            lblTitleSoPhongDat.TabIndex = 1;
            lblTitleSoPhongDat.Text = "Số phòng đặt";

            // 
            // lblSoPhongDat
            // 
            lblSoPhongDat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSoPhongDat.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblSoPhongDat.ForeColor = System.Drawing.Color.White;
            lblSoPhongDat.Location = new System.Drawing.Point(82, 42);
            lblSoPhongDat.Name = "lblSoPhongDat";
            lblSoPhongDat.Size = new System.Drawing.Size(230, 32);
            lblSoPhongDat.TabIndex = 2;
            lblSoPhongDat.Text = "0";

            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            tlpBody.Controls.Add(tlpLeftColumn, 0, 0);
            tlpBody.Controls.Add(tlpRightColumn, 1, 0);
            tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpBody.Location = new System.Drawing.Point(12, 112);
            tlpBody.Margin = new System.Windows.Forms.Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpBody.Size = new System.Drawing.Size(996, 502);
            tlpBody.TabIndex = 1;

            // 
            // tlpLeftColumn
            // 
            tlpLeftColumn.ColumnCount = 1;
            tlpLeftColumn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpLeftColumn.Controls.Add(tlpTopRankings, 0, 0);
            tlpLeftColumn.Controls.Add(pnlCardPie, 0, 1);
            tlpLeftColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpLeftColumn.Location = new System.Drawing.Point(0, 0);
            tlpLeftColumn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            tlpLeftColumn.Name = "tlpLeftColumn";
            tlpLeftColumn.RowCount = 2;
            tlpLeftColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            tlpLeftColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpLeftColumn.Size = new System.Drawing.Size(440, 502);
            tlpLeftColumn.TabIndex = 0;

            // 
            // tlpTopRankings
            // 
            tlpTopRankings.ColumnCount = 1;
            tlpTopRankings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpTopRankings.Controls.Add(pnlTop1, 0, 0);
            tlpTopRankings.Controls.Add(pnlTop2, 0, 1);
            tlpTopRankings.Controls.Add(pnlTop3, 0, 2);
            tlpTopRankings.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpTopRankings.Location = new System.Drawing.Point(0, 0);
            tlpTopRankings.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            tlpTopRankings.Name = "tlpTopRankings";
            tlpTopRankings.RowCount = 3;
            tlpTopRankings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tlpTopRankings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tlpTopRankings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            tlpTopRankings.Size = new System.Drawing.Size(440, 202);
            tlpTopRankings.TabIndex = 0;

            // 
            // pnlTop1
            // 
            pnlTop1.BackColor = System.Drawing.Color.White;
            pnlTop1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlTop1.Controls.Add(pbTop1);
            pnlTop1.Controls.Add(lblTop1Title);
            pnlTop1.Controls.Add(lblTopDoanhThuPhong);
            pnlTop1.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlTop1.Location = new System.Drawing.Point(0, 0);
            pnlTop1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            pnlTop1.Name = "pnlTop1";
            pnlTop1.Size = new System.Drawing.Size(440, 62);
            pnlTop1.TabIndex = 0;

            // 
            // pbTop1
            // 
            pbTop1.Image = Properties.Resources.top1;
            pbTop1.Location = new System.Drawing.Point(12, 10);
            pbTop1.Name = "pbTop1";
            pbTop1.Size = new System.Drawing.Size(40, 40);
            pbTop1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbTop1.TabIndex = 0;
            pbTop1.TabStop = false;

            // 
            // lblTop1Title
            // 
            lblTop1Title.AutoSize = true;
            lblTop1Title.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTop1Title.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTop1Title.Location = new System.Drawing.Point(64, 8);
            lblTop1Title.Name = "lblTop1Title";
            lblTop1Title.Size = new System.Drawing.Size(217, 17);
            lblTop1Title.TabIndex = 1;
            lblTop1Title.Text = "Loại phòng doanh thu cao nhất";

            // 
            // lblTopDoanhThuPhong
            // 
            lblTopDoanhThuPhong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblTopDoanhThuPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            lblTopDoanhThuPhong.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            lblTopDoanhThuPhong.Location = new System.Drawing.Point(64, 30);
            lblTopDoanhThuPhong.Name = "lblTopDoanhThuPhong";
            lblTopDoanhThuPhong.Size = new System.Drawing.Size(364, 22);
            lblTopDoanhThuPhong.TabIndex = 2;
            lblTopDoanhThuPhong.Text = "Chưa có dữ liệu";

            // 
            // pnlTop2
            // 
            pnlTop2.BackColor = System.Drawing.Color.White;
            pnlTop2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlTop2.Controls.Add(pbTop2);
            pnlTop2.Controls.Add(lblTop2Title);
            pnlTop2.Controls.Add(lblTopPhongDat);
            pnlTop2.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlTop2.Location = new System.Drawing.Point(0, 67);
            pnlTop2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            pnlTop2.Name = "pnlTop2";
            pnlTop2.Size = new System.Drawing.Size(440, 62);
            pnlTop2.TabIndex = 1;

            // 
            // pbTop2
            // 
            pbTop2.Image = Properties.Resources.top2;
            pbTop2.Location = new System.Drawing.Point(12, 10);
            pbTop2.Name = "pbTop2";
            pbTop2.Size = new System.Drawing.Size(40, 40);
            pbTop2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbTop2.TabIndex = 0;
            pbTop2.TabStop = false;

            // 
            // lblTop2Title
            // 
            lblTop2Title.AutoSize = true;
            lblTop2Title.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTop2Title.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTop2Title.Location = new System.Drawing.Point(64, 8);
            lblTop2Title.Name = "lblTop2Title";
            lblTop2Title.Size = new System.Drawing.Size(230, 17);
            lblTop2Title.TabIndex = 1;
            lblTop2Title.Text = "Loại phòng được đặt nhiều nhất";

            // 
            // lblTopPhongDat
            // 
            lblTopPhongDat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblTopPhongDat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            lblTopPhongDat.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            lblTopPhongDat.Location = new System.Drawing.Point(64, 30);
            lblTopPhongDat.Name = "lblTopPhongDat";
            lblTopPhongDat.Size = new System.Drawing.Size(364, 22);
            lblTopPhongDat.TabIndex = 2;
            lblTopPhongDat.Text = "Chưa có dữ liệu";

            // 
            // pnlTop3
            // 
            pnlTop3.BackColor = System.Drawing.Color.White;
            pnlTop3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlTop3.Controls.Add(pbTop3);
            pnlTop3.Controls.Add(lblTop3Title);
            pnlTop3.Controls.Add(lblTopDichVu);
            pnlTop3.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlTop3.Location = new System.Drawing.Point(0, 134);
            pnlTop3.Margin = new System.Windows.Forms.Padding(0);
            pnlTop3.Name = "pnlTop3";
            pnlTop3.Size = new System.Drawing.Size(440, 68);
            pnlTop3.TabIndex = 2;

            // 
            // pbTop3
            // 
            pbTop3.Image = Properties.Resources.top3;
            pbTop3.Location = new System.Drawing.Point(12, 12);
            pbTop3.Name = "pbTop3";
            pbTop3.Size = new System.Drawing.Size(40, 40);
            pbTop3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pbTop3.TabIndex = 0;
            pbTop3.TabStop = false;

            // 
            // lblTop3Title
            // 
            lblTop3Title.AutoSize = true;
            lblTop3Title.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTop3Title.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTop3Title.Location = new System.Drawing.Point(64, 10);
            lblTop3Title.Name = "lblTop3Title";
            lblTop3Title.Size = new System.Drawing.Size(192, 17);
            lblTop3Title.TabIndex = 1;
            lblTop3Title.Text = "Dịch vụ doanh thu cao nhất";

            // 
            // lblTopDichVu
            // 
            lblTopDichVu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblTopDichVu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            lblTopDichVu.ForeColor = System.Drawing.Color.FromArgb(211, 84, 0);
            lblTopDichVu.Location = new System.Drawing.Point(64, 32);
            lblTopDichVu.Name = "lblTopDichVu";
            lblTopDichVu.Size = new System.Drawing.Size(364, 22);
            lblTopDichVu.TabIndex = 2;
            lblTopDichVu.Text = "Chưa có dữ liệu";

            // 
            // pnlCardPie
            // 
            pnlCardPie.BackColor = System.Drawing.Color.White;
            pnlCardPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlCardPie.Controls.Add(pnlBieuDoTron);
            pnlCardPie.Controls.Add(lblTitlePie);
            pnlCardPie.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlCardPie.Location = new System.Drawing.Point(0, 210);
            pnlCardPie.Margin = new System.Windows.Forms.Padding(0);
            pnlCardPie.Name = "pnlCardPie";
            pnlCardPie.Size = new System.Drawing.Size(440, 292);
            pnlCardPie.TabIndex = 1;

            // 
            // lblTitlePie
            // 
            lblTitlePie.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitlePie.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitlePie.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTitlePie.Location = new System.Drawing.Point(0, 0);
            lblTitlePie.Name = "lblTitlePie";
            lblTitlePie.Padding = new System.Windows.Forms.Padding(10, 6, 10, 0);
            lblTitlePie.Size = new System.Drawing.Size(438, 30);
            lblTitlePie.TabIndex = 0;
            lblTitlePie.Text = "Các dịch vụ được sử dụng";

            // 
            // pnlBieuDoTron
            // 
            pnlBieuDoTron.BackColor = System.Drawing.Color.White;
            pnlBieuDoTron.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBieuDoTron.Location = new System.Drawing.Point(0, 30);
            pnlBieuDoTron.Name = "pnlBieuDoTron";
            pnlBieuDoTron.Size = new System.Drawing.Size(438, 260);
            pnlBieuDoTron.TabIndex = 1;
            pnlBieuDoTron.Paint += pnlBieuDoTron_Paint;
            pnlBieuDoTron.Resize += pnlChart_Resize;

            // 
            // tlpRightColumn
            // 
            tlpRightColumn.ColumnCount = 1;
            tlpRightColumn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRightColumn.Controls.Add(pnlCardBarDoanhThu, 0, 0);
            tlpRightColumn.Controls.Add(pnlCardBarSoPhong, 0, 1);
            tlpRightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpRightColumn.Location = new System.Drawing.Point(452, 0);
            tlpRightColumn.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            tlpRightColumn.Name = "tlpRightColumn";
            tlpRightColumn.RowCount = 2;
            tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpRightColumn.Size = new System.Drawing.Size(544, 502);
            tlpRightColumn.TabIndex = 1;

            // 
            // pnlCardBarDoanhThu
            // 
            pnlCardBarDoanhThu.BackColor = System.Drawing.Color.White;
            pnlCardBarDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlCardBarDoanhThu.Controls.Add(pnlBieuDoDoanhThuPhong);
            pnlCardBarDoanhThu.Controls.Add(lblTitleBarDoanhThu);
            pnlCardBarDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlCardBarDoanhThu.Location = new System.Drawing.Point(0, 0);
            pnlCardBarDoanhThu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            pnlCardBarDoanhThu.Name = "pnlCardBarDoanhThu";
            pnlCardBarDoanhThu.Size = new System.Drawing.Size(544, 243);
            pnlCardBarDoanhThu.TabIndex = 0;

            // 
            // lblTitleBarDoanhThu
            // 
            lblTitleBarDoanhThu.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitleBarDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitleBarDoanhThu.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTitleBarDoanhThu.Location = new System.Drawing.Point(0, 0);
            lblTitleBarDoanhThu.Name = "lblTitleBarDoanhThu";
            lblTitleBarDoanhThu.Padding = new System.Windows.Forms.Padding(10, 6, 10, 0);
            lblTitleBarDoanhThu.Size = new System.Drawing.Size(542, 30);
            lblTitleBarDoanhThu.TabIndex = 0;
            lblTitleBarDoanhThu.Text = "Doanh thu thuê phòng";

            // 
            // pnlBieuDoDoanhThuPhong
            // 
            pnlBieuDoDoanhThuPhong.BackColor = System.Drawing.Color.White;
            pnlBieuDoDoanhThuPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBieuDoDoanhThuPhong.Location = new System.Drawing.Point(0, 30);
            pnlBieuDoDoanhThuPhong.Name = "pnlBieuDoDoanhThuPhong";
            pnlBieuDoDoanhThuPhong.Size = new System.Drawing.Size(542, 211);
            pnlBieuDoDoanhThuPhong.TabIndex = 1;
            pnlBieuDoDoanhThuPhong.Paint += pnlBieuDoDoanhThuPhong_Paint;
            pnlBieuDoDoanhThuPhong.Resize += pnlChart_Resize;

            // 
            // pnlCardBarSoPhong
            // 
            pnlCardBarSoPhong.BackColor = System.Drawing.Color.White;
            pnlCardBarSoPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlCardBarSoPhong.Controls.Add(pnlBieuDoSoPhongDat);
            pnlCardBarSoPhong.Controls.Add(lblTitleBarSoPhong);
            pnlCardBarSoPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlCardBarSoPhong.Location = new System.Drawing.Point(0, 251);
            pnlCardBarSoPhong.Margin = new System.Windows.Forms.Padding(0);
            pnlCardBarSoPhong.Name = "pnlCardBarSoPhong";
            pnlCardBarSoPhong.Size = new System.Drawing.Size(544, 251);
            pnlCardBarSoPhong.TabIndex = 1;

            // 
            // lblTitleBarSoPhong
            // 
            lblTitleBarSoPhong.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitleBarSoPhong.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitleBarSoPhong.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            lblTitleBarSoPhong.Location = new System.Drawing.Point(0, 0);
            lblTitleBarSoPhong.Name = "lblTitleBarSoPhong";
            lblTitleBarSoPhong.Padding = new System.Windows.Forms.Padding(10, 6, 10, 0);
            lblTitleBarSoPhong.Size = new System.Drawing.Size(542, 30);
            lblTitleBarSoPhong.TabIndex = 0;
            lblTitleBarSoPhong.Text = "Số phòng được đặt";

            // 
            // pnlBieuDoSoPhongDat
            // 
            pnlBieuDoSoPhongDat.BackColor = System.Drawing.Color.White;
            pnlBieuDoSoPhongDat.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBieuDoSoPhongDat.Location = new System.Drawing.Point(0, 30);
            pnlBieuDoSoPhongDat.Name = "pnlBieuDoSoPhongDat";
            pnlBieuDoSoPhongDat.Size = new System.Drawing.Size(542, 219);
            pnlBieuDoSoPhongDat.TabIndex = 1;
            pnlBieuDoSoPhongDat.Paint += pnlBieuDoSoPhongDat_Paint;
            pnlBieuDoSoPhongDat.Resize += pnlChart_Resize;

            // 
            // FormThongKe
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(242, 245, 249);
            ClientSize = new System.Drawing.Size(1020, 680);
            Controls.Add(tlpMain);
            Controls.Add(pnlTopFilter);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "FormThongKe";
            Text = "Thống kê";
            Load += FormThongKe_Load;

            pnlTopFilter.ResumeLayout(false);
            pnlTopFilter.PerformLayout();
            tlpMain.ResumeLayout(false);
            tlpKpiCards.ResumeLayout(false);
            pnlKpiDoanhThuPhong.ResumeLayout(false);
            pnlKpiDoanhThuPhong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbDoanhThuPhong).EndInit();
            pnlKpiDoanhThuDichVu.ResumeLayout(false);
            pnlKpiDoanhThuDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbDoanhThuDichVu).EndInit();
            pnlKpiSoPhongDat.ResumeLayout(false);
            pnlKpiSoPhongDat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbSoPhongDat).EndInit();
            tlpBody.ResumeLayout(false);
            tlpLeftColumn.ResumeLayout(false);
            tlpTopRankings.ResumeLayout(false);
            pnlTop1.ResumeLayout(false);
            pnlTop1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbTop1).EndInit();
            pnlTop2.ResumeLayout(false);
            pnlTop2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbTop2).EndInit();
            pnlTop3.ResumeLayout(false);
            pnlTop3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbTop3).EndInit();
            pnlCardPie.ResumeLayout(false);
            tlpRightColumn.ResumeLayout(false);
            pnlCardBarDoanhThu.ResumeLayout(false);
            pnlCardBarSoPhong.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTopFilter;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXemThongKe;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpKpiCards;
        private System.Windows.Forms.Panel pnlKpiDoanhThuPhong;
        private System.Windows.Forms.PictureBox pbDoanhThuPhong;
        private System.Windows.Forms.Label lblTitleDoanhThuPhong;
        private System.Windows.Forms.Label lblDoanhThuPhong;
        private System.Windows.Forms.Panel pnlKpiDoanhThuDichVu;
        private System.Windows.Forms.PictureBox pbDoanhThuDichVu;
        private System.Windows.Forms.Label lblTitleDoanhThuDichVu;
        private System.Windows.Forms.Label lblDoanhThuDichVu;
        private System.Windows.Forms.Panel pnlKpiSoPhongDat;
        private System.Windows.Forms.PictureBox pbSoPhongDat;
        private System.Windows.Forms.Label lblTitleSoPhongDat;
        private System.Windows.Forms.Label lblSoPhongDat;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private System.Windows.Forms.TableLayoutPanel tlpLeftColumn;
        private System.Windows.Forms.TableLayoutPanel tlpTopRankings;
        private System.Windows.Forms.Panel pnlTop1;
        private System.Windows.Forms.PictureBox pbTop1;
        private System.Windows.Forms.Label lblTop1Title;
        private System.Windows.Forms.Label lblTopDoanhThuPhong;
        private System.Windows.Forms.Panel pnlTop2;
        private System.Windows.Forms.PictureBox pbTop2;
        private System.Windows.Forms.Label lblTop2Title;
        private System.Windows.Forms.Label lblTopPhongDat;
        private System.Windows.Forms.Panel pnlTop3;
        private System.Windows.Forms.PictureBox pbTop3;
        private System.Windows.Forms.Label lblTop3Title;
        private System.Windows.Forms.Label lblTopDichVu;
        private System.Windows.Forms.Panel pnlCardPie;
        private System.Windows.Forms.Label lblTitlePie;
        private System.Windows.Forms.Panel pnlBieuDoTron;
        private System.Windows.Forms.TableLayoutPanel tlpRightColumn;
        private System.Windows.Forms.Panel pnlCardBarDoanhThu;
        private System.Windows.Forms.Label lblTitleBarDoanhThu;
        private System.Windows.Forms.Panel pnlBieuDoDoanhThuPhong;
        private System.Windows.Forms.Panel pnlCardBarSoPhong;
        private System.Windows.Forms.Label lblTitleBarSoPhong;
        private System.Windows.Forms.Panel pnlBieuDoSoPhongDat;
    }
}
