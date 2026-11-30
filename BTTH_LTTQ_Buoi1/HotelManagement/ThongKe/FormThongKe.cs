using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.ThongKe
{
    public partial class FormThongKe : Form
    {
        private readonly CultureInfo viVn = CultureInfo.GetCultureInfo("vi-VN");

        private sealed record PieSliceItem(string Label, int Count);
        private sealed record BarChartItem(string Label, decimal Value);

        private List<PieSliceItem> pieDichVu = new();
        private List<BarChartItem> barDoanhThuPhong = new();
        private List<BarChartItem> barSoPhongDat = new();

        private static readonly Color[] PiePalette =
        {
            Color.FromArgb(52, 152, 219),
            Color.FromArgb(231, 76, 60),
            Color.FromArgb(46, 204, 113),
            Color.FromArgb(241, 196, 15),
            Color.FromArgb(155, 89, 182),
            Color.FromArgb(230, 126, 34),
            Color.FromArgb(26, 188, 156),
            Color.FromArgb(52, 73, 94)
        };

        public FormThongKe()
        {
            InitializeComponent();
            EnableDoubleBuffered(pnlBieuDoTron);
            EnableDoubleBuffered(pnlBieuDoDoanhThuPhong);
            EnableDoubleBuffered(pnlBieuDoSoPhongDat);
        }

        private static void EnableDoubleBuffered(Panel panel)
        {
            typeof(Panel).InvokeMember(
                "DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                panel,
                new object[] { true });
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
            dtpDenNgay.Value = today;
            LoadThongKe();
        }

        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void pnlChart_Resize(object sender, EventArgs e)
        {
            if (sender is Control control)
            {
                control.Invalidate();
            }
        }

        private void LoadThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime denNgayInclusive = denNgay.AddDays(1);

            using var db = new HotelManagementContext();

            List<string> tenLoaiPhongs = db.LoaiPhongs
                .AsNoTracking()
                .OrderBy(lp => lp.TenLph)
                .Select(lp => lp.TenLph)
                .ToList();

            // 1. Doanh thu thuê phòng (dựa trên Hóa đơn chưa xóa và CTDP chưa xóa)
            var dsHoaDon = db.HoaDons
                .AsNoTracking()
                .Where(hd => hd.DaXoa != true
                    && hd.NgHd >= tuNgay
                    && hd.NgHd < denNgayInclusive
                    && hd.MaCtdpNavigation != null
                    && hd.MaCtdpNavigation.DaXoa != true)
                .Select(hd => new
                {
                    TenLoaiPhong = hd.MaCtdpNavigation.MaPhNavigation != null
                        && hd.MaCtdpNavigation.MaPhNavigation.MaLphNavigation != null
                        ? hd.MaCtdpNavigation.MaPhNavigation.MaLphNavigation.TenLph
                        : "Khác",
                    TienPhong = hd.MaCtdpNavigation.ThanhTien ?? 0m
                })
                .ToList();

            decimal tongDoanhThuPhong = dsHoaDon.Sum(x => x.TienPhong);
            lblDoanhThuPhong.Text = $"{tongDoanhThuPhong.ToString("#,##0", viVn)} VND";

            var doanhThuTheoLoaiPhong = dsHoaDon
                .GroupBy(x => x.TenLoaiPhong)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.TienPhong));

            barDoanhThuPhong = tenLoaiPhongs
                .Select(ten => new BarChartItem(ten, doanhThuTheoLoaiPhong.GetValueOrDefault(ten, 0m)))
                .ToList();

            foreach (var extra in doanhThuTheoLoaiPhong.Where(kv => !tenLoaiPhongs.Contains(kv.Key)))
            {
                barDoanhThuPhong.Add(new BarChartItem(extra.Key, extra.Value));
            }

            var topDoanhThuPhong = doanhThuTheoLoaiPhong
                .Where(kv => kv.Value > 0m)
                .OrderByDescending(kv => kv.Value)
                .FirstOrDefault();

            lblTopDoanhThuPhong.Text = string.IsNullOrEmpty(topDoanhThuPhong.Key)
                ? "Chưa có dữ liệu"
                : $"{topDoanhThuPhong.Key} ({topDoanhThuPhong.Value.ToString("#,##0", viVn)} VND)";

            // 2. Doanh thu dịch vụ & biểu đồ tròn dịch vụ
            var dsDichVu = db.Ctdvs
                .AsNoTracking()
                .Where(ctdv => ctdv.DaXoa != true
                    && ctdv.MaCtdpNavigation != null
                    && ctdv.MaCtdpNavigation.DaXoa != true
                    && ctdv.MaCtdpNavigation.HoaDons.Any(hd =>
                        hd.DaXoa != true
                        && hd.NgHd >= tuNgay
                        && hd.NgHd < denNgayInclusive))
                .Select(ctdv => new
                {
                    TenDv = ctdv.MaDvNavigation != null ? ctdv.MaDvNavigation.TenDv : ctdv.MaDv,
                    ctdv.Sl,
                    ThanhTien = ctdv.ThanhTien
                        ?? (ctdv.Sl * (ctdv.MaDvNavigation != null ? ctdv.MaDvNavigation.DonGia : ctdv.DonGia ?? 0m))
                })
                .ToList();

            decimal tongDoanhThuDichVu = dsDichVu.Sum(x => x.ThanhTien);
            lblDoanhThuDichVu.Text = $"{tongDoanhThuDichVu.ToString("#,##0", viVn)} VND";

            pieDichVu = dsDichVu
                .GroupBy(x => x.TenDv)
                .Select(g => new PieSliceItem(g.Key, g.Sum(x => x.Sl)))
                .Where(x => x.Count > 0)
                .OrderByDescending(x => x.Count)
                .ToList();

            var topDichVu = dsDichVu
                .GroupBy(x => x.TenDv)
                .Select(g => new { TenDv = g.Key, DoanhThu = g.Sum(x => x.ThanhTien) })
                .OrderByDescending(x => x.DoanhThu)
                .FirstOrDefault();

            lblTopDichVu.Text = topDichVu == null || topDichVu.DoanhThu <= 0m
                ? "Chưa có dữ liệu"
                : $"{topDichVu.TenDv} ({topDichVu.DoanhThu.ToString("#,##0", viVn)} VND)";

            // 3. Số phòng đặt & biểu đồ cột số phòng được đặt
            var dsDatPhong = db.Ctdps
                .AsNoTracking()
                .Where(ctdp => ctdp.DaXoa != true
                    && ctdp.CheckIn >= tuNgay
                    && ctdp.CheckIn < denNgayInclusive)
                .Select(ctdp => ctdp.MaPhNavigation != null && ctdp.MaPhNavigation.MaLphNavigation != null
                    ? ctdp.MaPhNavigation.MaLphNavigation.TenLph
                    : "Khác")
                .ToList();

            lblSoPhongDat.Text = dsDatPhong.Count.ToString("#,##0", viVn);

            var soLuotTheoLoaiPhong = dsDatPhong
                .GroupBy(ten => ten)
                .ToDictionary(g => g.Key, g => g.Count());

            barSoPhongDat = tenLoaiPhongs
                .Select(ten => new BarChartItem(ten, soLuotTheoLoaiPhong.GetValueOrDefault(ten, 0)))
                .ToList();

            foreach (var extra in soLuotTheoLoaiPhong.Where(kv => !tenLoaiPhongs.Contains(kv.Key)))
            {
                barSoPhongDat.Add(new BarChartItem(extra.Key, extra.Value));
            }

            var topPhongDat = soLuotTheoLoaiPhong
                .Where(kv => kv.Value > 0)
                .OrderByDescending(kv => kv.Value)
                .FirstOrDefault();

            lblTopPhongDat.Text = string.IsNullOrEmpty(topPhongDat.Key)
                ? "Chưa có dữ liệu"
                : $"{topPhongDat.Key} ({topPhongDat.Value} lượt)";

            pnlBieuDoTron.Invalidate();
            pnlBieuDoDoanhThuPhong.Invalidate();
            pnlBieuDoSoPhongDat.Invalidate();
        }

        private void pnlBieuDoTron_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Rectangle bounds = pnlBieuDoTron.ClientRectangle;
            if (bounds.Width < 120 || bounds.Height < 100)
            {
                return;
            }

            int total = pieDichVu.Sum(x => x.Count);
            if (pieDichVu.Count == 0 || total <= 0)
            {
                DrawEmptyState(g, bounds, "Không có dữ liệu dịch vụ trong khoảng thời gian này");
                return;
            }

            int legendWidth = Math.Min(175, Math.Max(130, bounds.Width / 3));
            int availableDiameter = Math.Min(bounds.Width - legendWidth - 32, bounds.Height - 28);
            int diameter = Math.Max(80, availableDiameter);
            int pieX = 18 + Math.Max(0, (bounds.Width - legendWidth - 28 - diameter) / 2);
            int pieY = Math.Max(10, (bounds.Height - diameter) / 2);
            var pieRect = new Rectangle(pieX, pieY, diameter, diameter);

            float startAngle = -90f;
            using var sliceFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var sliceBorderPen = new Pen(Color.White, 2f);
            using var centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < pieDichVu.Count; i++)
            {
                PieSliceItem slice = pieDichVu[i];
                float sweepAngle = (float)slice.Count / total * 360f;
                Color sliceColor = PiePalette[i % PiePalette.Length];

                using var brush = new SolidBrush(sliceColor);
                g.FillPie(brush, pieRect, startAngle, sweepAngle);
                g.DrawPie(sliceBorderPen, pieRect, startAngle, sweepAngle);

                if (sweepAngle >= 18f)
                {
                    double midRad = (startAngle + sweepAngle / 2f) * Math.PI / 180.0;
                    float labelRadius = diameter * 0.33f;
                    float cx = pieRect.X + diameter / 2f + (float)(Math.Cos(midRad) * labelRadius);
                    float cy = pieRect.Y + diameter / 2f + (float)(Math.Sin(midRad) * labelRadius);
                    g.DrawString(slice.Count.ToString(viVn), sliceFont, Brushes.White, new PointF(cx, cy), centerFormat);
                }

                startAngle += sweepAngle;
            }

            // Vẽ chú thích bên phải biểu đồ tròn
            int legendX = pieRect.Right + 16;
            int legendY = Math.Max(14, pieRect.Top);
            using var legendFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            using var textBrush = new SolidBrush(Color.FromArgb(44, 62, 80));

            for (int i = 0; i < pieDichVu.Count; i++)
            {
                int rowY = legendY + i * 22;
                if (rowY + 18 > bounds.Bottom)
                {
                    break;
                }

                Color color = PiePalette[i % PiePalette.Length];
                using var swatchBrush = new SolidBrush(color);
                g.FillRectangle(swatchBrush, legendX, rowY + 3, 12, 12);

                string labelText = $"{pieDichVu[i].Label} ({pieDichVu[i].Count})";
                var textRect = new RectangleF(legendX + 18, rowY, Math.Max(40, bounds.Right - legendX - 24), 20);
                using var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                g.DrawString(labelText, legendFont, textBrush, textRect, sf);
            }
        }

        private void pnlBieuDoDoanhThuPhong_Paint(object sender, PaintEventArgs e)
        {
            DrawBarChart(
                e.Graphics,
                pnlBieuDoDoanhThuPhong.ClientRectangle,
                barDoanhThuPhong,
                "Doanh thu theo loại phòng",
                Color.FromArgb(52, 152, 219),
                isCurrency: true);
        }

        private void pnlBieuDoSoPhongDat_Paint(object sender, PaintEventArgs e)
        {
            DrawBarChart(
                e.Graphics,
                pnlBieuDoSoPhongDat.ClientRectangle,
                barSoPhongDat,
                "Số lượng đặt",
                Color.FromArgb(52, 152, 219),
                isCurrency: false);
        }

        private void DrawBarChart(
            Graphics g,
            Rectangle bounds,
            List<BarChartItem> items,
            string legendLabel,
            Color barColor,
            bool isCurrency)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (bounds.Width < 160 || bounds.Height < 110)
            {
                return;
            }

            if (items.Count == 0 || items.All(i => i.Value <= 0m))
            {
                DrawEmptyState(g, bounds, "Không có dữ liệu trong khoảng thời gian này");
                return;
            }

            const int leftMargin = 84;
            const int rightMargin = 20;
            const int topMargin = 24;
            const int bottomMargin = 38;

            Rectangle plotRect = new(
                leftMargin,
                topMargin,
                Math.Max(60, bounds.Width - leftMargin - rightMargin),
                Math.Max(40, bounds.Height - topMargin - bottomMargin));

            decimal rawMax = items.Max(i => i.Value);
            decimal niceMax = CalculateNiceAxisMax(rawMax, isCurrency);
            if (niceMax <= 0m)
            {
                niceMax = 1m;
            }

            using var gridPen = new Pen(Color.FromArgb(230, 234, 240), 1f);
            using var axisPen = new Pen(Color.FromArgb(180, 190, 200), 1.2f);
            using var axisFont = new Font("Segoe UI", 8F, FontStyle.Regular);
            using var valueFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var axisBrush = new SolidBrush(Color.FromArgb(90, 102, 114));
            using var barBrush = new SolidBrush(barColor);

            const int gridSteps = 4;
            using var yFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            for (int step = 0; step <= gridSteps; step++)
            {
                float y = plotRect.Bottom - (plotRect.Height * step / (float)gridSteps);
                g.DrawLine(step == 0 ? axisPen : gridPen, plotRect.Left, y, plotRect.Right, y);

                decimal tickVal = niceMax * step / gridSteps;
                string tickText = isCurrency
                    ? tickVal.ToString("#,##0", viVn)
                    : Math.Round(tickVal, MidpointRounding.AwayFromZero).ToString("#,##0", viVn);
                g.DrawString(tickText, axisFont, axisBrush, new RectangleF(4, y - 10, leftMargin - 10, 20), yFormat);
            }

            g.DrawLine(axisPen, plotRect.Left, plotRect.Top, plotRect.Left, plotRect.Bottom);

            // Legend ở góc trên phải
            SizeF legendSize = g.MeasureString(legendLabel, axisFont);
            float legendX = Math.Max(plotRect.Left + 8, plotRect.Right - legendSize.Width - 20);
            g.FillRectangle(barBrush, legendX, 6, 12, 12);
            g.DrawString(legendLabel, axisFont, axisBrush, legendX + 16, 4);

            // Vẽ các cột
            int count = items.Count;
            float slotWidth = (float)plotRect.Width / count;
            float barWidth = Math.Min(48f, Math.Max(14f, slotWidth * 0.48f));

            using var xFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            using var topValFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far };

            for (int i = 0; i < count; i++)
            {
                BarChartItem item = items[i];
                float slotCenterX = plotRect.Left + (i + 0.5f) * slotWidth;
                float ratio = (float)(item.Value / niceMax);
                float barHeight = Math.Max(item.Value > 0m ? 3f : 0f, ratio * plotRect.Height);

                float barX = slotCenterX - barWidth / 2f;
                float barY = plotRect.Bottom - barHeight;

                if (barHeight > 0f)
                {
                    g.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                    string valLabel = isCurrency
                        ? item.Value.ToString("#,##0", viVn)
                        : ((int)item.Value).ToString(viVn);
                    g.DrawString(
                        valLabel,
                        valueFont,
                        axisBrush,
                        new RectangleF(slotCenterX - slotWidth / 2f, Math.Max(2, barY - 18), slotWidth, 16),
                        topValFormat);
                }

                g.DrawString(
                    item.Label,
                    axisFont,
                    axisBrush,
                    new RectangleF(slotCenterX - slotWidth / 2f, plotRect.Bottom + 6, slotWidth, 26),
                    xFormat);
            }
        }

        private static decimal CalculateNiceAxisMax(decimal maxValue, bool isCurrency)
        {
            if (maxValue <= 0m)
            {
                return isCurrency ? 100000m : 4m;
            }

            if (!isCurrency && maxValue <= 4m)
            {
                return 4m;
            }

            double target = (double)maxValue * 1.15;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(target)));
            double normalized = target / magnitude;

            double niceNormalized = normalized switch
            {
                <= 1.0 => 1.0,
                <= 2.0 => 2.0,
                <= 4.0 => 4.0,
                <= 5.0 => 5.0,
                <= 8.0 => 8.0,
                _ => 10.0
            };

            return (decimal)(niceNormalized * magnitude);
        }

        private static void DrawEmptyState(Graphics g, Rectangle bounds, string message)
        {
            using var font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using var brush = new SolidBrush(Color.Gray);
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(message, font, brush, bounds, format);
        }
    }
}
