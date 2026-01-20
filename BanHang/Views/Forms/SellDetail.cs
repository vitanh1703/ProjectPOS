using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using BanHang.Controllers;
using BanHang.Models.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;
using ScrollBars = System.Windows.Forms.ScrollBars;
using Table = iText.Layout.Element.Table;
using VerticalAlignment = iText.Layout.Properties.VerticalAlignment;

namespace BanHang.Views.Forms
{
    public partial class SellDetail : Form
    {
        private SellDetailController _sellDetailController = new SellDetailController();
        private SellDTO sellDTOs;
        public SellDetail()
        {
            InitializeComponent();
        }
        public void Init(SellDTO sellDTO)
        {
            sellDTOs = sellDTO;
            if (sellDTO != null)
            {
                lbID.Text = sellDTO.OrderID.ToString();
                lbName.Text = sellDTO.EmployeeName;
                lbDate.Text = sellDTO.OrderDate.ToString("dd/MM/yyyy");
                lbTotalAmount.Text = sellDTO.FinalTotalAmount.ToString("N0");
                LoadDataPurchaseDetail();
            }
        }

        public void LoadDataPurchaseDetail()
        {
            List<SellDetailDTO> purDetails = _sellDetailController.GetListSellDetail(sellDTOs.OrderID);

            if (purDetails != null)
            {
                dgvCartDetail.DataSource = null;
                dgvCartDetail.DataSource = purDetails;
                FormatDataGridView();
            }
        }

        private void FormatDataGridView()
        {
            if (dgvCartDetail.Columns.Count == 0) return;
            dgvCartDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCartDetail.ColumnHeadersHeight = 50;
            dgvCartDetail.Columns["ProductName"].HeaderText = "Tên sản phẩm";
            dgvCartDetail.Columns["ProductName"].Width = 300;
            dgvCartDetail.Columns["Quantity"].HeaderText = "Số lượng";
            dgvCartDetail.Columns["Quantity"].Width = 230;
            dgvCartDetail.Columns["Quantity"].DefaultCellStyle.Format = "N0";
            dgvCartDetail.Columns["UnitPrice"].HeaderText = "Giá nhập";
            dgvCartDetail.Columns["UnitPrice"].Width = 250;
            dgvCartDetail.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
            dgvCartDetail.Columns["Price"].HeaderText = "Thành tiền";
            dgvCartDetail.Columns["Price"].Width = 120;
            dgvCartDetail.Columns["Price"].DefaultCellStyle.Format = "N0";
            dgvCartDetail.Columns["Price"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvCartDetail.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCartDetail.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCartDetail.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCartDetail.ScrollBars = ScrollBars.Vertical;
            dgvCartDetail.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void ptbExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Kiểm tra file có bị khóa hay không
        private bool IsFileInUse(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false; // File không bị khóa
                }
            }
            catch (IOException)
            {
                return true; // File bị khóa
            }
        }

        // Hàm xử lý xuất PDF
        private void btnExport_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu trước
            var purDetails = _sellDetailController.GetListSellDetail(sellDTOs.OrderID);
            if (purDetails == null || !purDetails.Any())
            {
                MessageBox.Show("Không có dữ liệu chi tiết!");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                FileName = $"HoaDon_{sellDTOs.OrderID}.pdf"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

            string filePath = saveFileDialog.FileName;

            // 2. Sử dụng cấu trúc lồng nhau chặt chẽ
            try
            {
                // Ghi trực tiếp vào file, dùng 'using' để tự động giải phóng tài nguyên
                using (PdfWriter writer = new PdfWriter(filePath))
                {
                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        using (Document document = new Document(pdf))
                        {

                            // Nạp font an toàn
                            PdfFont font = PdfFontFactory.CreateFont("C:\\Windows\\Fonts\\Arial.ttf", PdfEncodings.IDENTITY_H);

                            document.Add(new Paragraph("HÓA ĐƠN BÁN HÀNG")
                                .SetFont(font).SetFontSize(16).SetTextAlignment(TextAlignment.CENTER));

                            document.Add(new Paragraph($"Mã đơn: {sellDTOs.OrderID}").SetFont(font));
                            document.Add(new Paragraph($"Nhân viên: {sellDTOs.EmployeeName}").SetFont(font));
                            document.Add(new Paragraph("\n"));

                            Table table = new Table(new float[] { 4, 1, 2, 2 }).UseAllAvailableWidth();
                            table.AddHeaderCell(CreateCell("Tên sản phẩm", font, true));
                            table.AddHeaderCell(CreateCell("SL", font, true));
                            table.AddHeaderCell(CreateCell("Giá", font, true));
                            table.AddHeaderCell(CreateCell("T.Tiền", font, true));

                            foreach (var d in purDetails)
                            {
                                table.AddCell(CreateCell(d.ProductName, font));
                                table.AddCell(CreateCell(d.Quantity.ToString(), font));
                                table.AddCell(CreateCell(d.UnitPrice.ToString("N0"), font));
                                table.AddCell(CreateCell(d.Price.ToString("N0"), font));
                            }
                            document.Add(table);
                        }
                    }
                }
                MessageBox.Show("Xuất PDF thành công!");
            }
            catch (Exception ex)
            {
                // Bắt lỗi tại đây để chương trình không bị thoát đột ngột (Exit code 4294967295)
                MessageBox.Show("Lỗi xuất PDF: " + ex.Message);
            }
        }
        // Hàm hỗ trợ tạo ô table
        // Trong hàm CreateCell
        private Cell CreateCell(string content, PdfFont font, bool isHeader = false)
        {
            Paragraph paragraph = new Paragraph(content)
                .SetFont(font)
                .SetFontSize(isHeader ? 10 : 9);

            return new Cell()
                .Add(paragraph)
                .SetPadding(5)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                .SetHorizontalAlignment(
                    isHeader
                    ? iText.Layout.Properties.HorizontalAlignment.CENTER
                    : iText.Layout.Properties.HorizontalAlignment.LEFT
                );
        }
    }
}
