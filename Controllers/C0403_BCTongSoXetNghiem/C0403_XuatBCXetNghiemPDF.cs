using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem.DTO0403;
using System.Globalization;

namespace SixOs_Soft_demo_01.Controllers.C0403
{
    [Route("api/xuatbcpdf")]
    [ApiController]
    public class C0403_XuatBCXetNghiemPDF : ControllerBase
    {
        [HttpPost("exportpdf")]
        public IActionResult ExportPDF([FromBody] ExportRequest request)
        {
            if (request == null || request.Data == null || request.Data.Count == 0)
            {
                return BadRequest("Thiếu dữ liệu báo cáo!");
            }

            try
            {
                // Xử lý ngày
                DateTime? tuNgay = null, denNgay = null;
                if (!string.IsNullOrEmpty(request.TuNgay))
                    tuNgay = DateTime.ParseExact(request.TuNgay, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(request.DenNgay))
                    denNgay = DateTime.ParseExact(request.DenNgay, "dd-MM-yyyy", CultureInfo.InvariantCulture);

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(20);
                        page.DefaultTextStyle(x => x.FontFamily(Fonts.TimesNewRoman));

                        // Header
                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                // Đường dẫn tuyệt đối tới file logo
                                var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "dist", "img", "logo.png");
                                byte[] logoBytes = System.IO.File.Exists(logoPath) ? System.IO.File.ReadAllBytes(logoPath) : null;

                                row.ConstantItem(100).Column(col =>
                                {
                                    if (logoBytes != null)
                                        col.Item()
                                            .AlignMiddle()
                                            .Height(30)
                                            .Image(logoBytes);
                                });
                                row.RelativeItem().Column(col1 =>
                                {
                                    col1.Item().Text("BỆNH VIỆN UNG BƯỚU - " + request.TenChiNhanh)
                                            .FontSize(14).Bold();
                                    col1.Item().Text("Đ/C: Số 12 Đường 400, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh").FontSize(10);
                                    col1.Item().Text("Điện thoại: (028) 36227722 – (028) 38433021").FontSize(10);
                                    col1.Item().Text("Email: bvubhcm@gmail.com").FontSize(10);
                                });
                            });
                            
                            col.Item().PaddingTop(10).AlignCenter()
                               .Text("BÁO CÁO TỔNG SỐ XÉT NGHIỆM BỆNH NHÂN").Bold().FontSize(14);

                            col.Item().AlignCenter().Text("Đơn vị thống kê")
                                .Italic().FontSize(10);
                            col.Item().PaddingBottom(10).AlignRight().Text($"Từ ngày: {tuNgay:dd/MM/yyyy} Đến ngày: {denNgay:dd/MM/yyyy}")
                               .FontSize(10);

                        });
                        // ===== CONTENT (TABLE) =====
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40); // STT
                                columns.RelativeColumn(3);  // Tên XN
                                columns.ConstantColumn(60); // Viện phí
                                columns.ConstantColumn(60); // Dịch vụ
                                columns.ConstantColumn(80); // Khám chuyên khoa
                                columns.ConstantColumn(60); // Tổng
                            });

                            // ===== HEADER =====
                            table.Header(header =>
                            {
                                header.Cell().Border(1).Background("#d9d9d9").AlignCenter().AlignMiddle().Text("STT").Bold();
                                header.Cell().Border(1).Background("#d9d9d9").AlignCenter().AlignMiddle().Text("Tên XN").Bold();
                                header.Cell().Border(1).Background("#d9d9d9").AlignCenter().AlignMiddle().Text("Viện phí").Bold();
                                header.Cell().Border(1).Background("#d9d9d9").AlignCenter().AlignMiddle().Text("Dịch vụ").Bold();
                                header.Cell().Border(1).Background("#d9d9d9").AlignCenter().AlignMiddle().Text("Khám chuyên khoa").Bold();
                                header.Cell().Border(1).Background("#d9d9d9").AlignCenter().AlignMiddle().Text("Tổng").Bold();
                            });

                            // ===== GROUPED DATA =====
                            var groups = request.Data.GroupBy(x => x.TenKhoaPhong);
                            foreach (var group in groups)
                            {
                                // Dòng nhóm (khoa phòng)
                                var groupTotal = new
                                {
                                    VienPhi = group.Sum(x => x.VienPhi),
                                    DichVu = group.Sum(x => x.DichVu),
                                    KhamChuyenKhoa = group.Sum(x => x.KhamChuyenKhoa),
                                    Tong = group.Sum(x => x.Tong)
                                };

                                table.Cell().ColumnSpan(2)   // Gộp STT + Tên XN
                                    .Border(1).Background("#d9e1f2").Padding(5)
                                    .Text(group.Key).Bold();

                                table.Cell().Border(1).Background("#d9e1f2").AlignRight().AlignMiddle().Text(groupTotal.VienPhi.ToString("N0")).Bold();
                                table.Cell().Border(1).Background("#d9e1f2").AlignRight().AlignMiddle().Text(groupTotal.DichVu.ToString("N0")).Bold();
                                table.Cell().Border(1).Background("#d9e1f2").AlignRight().AlignMiddle().Text(groupTotal.KhamChuyenKhoa.ToString("N0")).Bold();
                                table.Cell().Border(1).Background("#d9e1f2").AlignRight().AlignMiddle().Text(groupTotal.Tong.ToString("N0")).Bold();

                                // Chi tiết xét nghiệm có STT
                                int stt = 1;
                                foreach (var xn in group)
                                {
                                    table.Cell().Border(1).AlignCenter().AlignMiddle().Text(stt++.ToString()); // STT
                                    table.Cell().Border(1).PaddingLeft(15).AlignMiddle().Text(xn.TenXetNghiem ?? "");
                                    table.Cell().Border(1).AlignRight().AlignMiddle().Text(xn.VienPhi.ToString("N0"));
                                    table.Cell().Border(1).AlignRight().AlignMiddle().Text(xn.DichVu.ToString("N0"));
                                    table.Cell().Border(1).AlignRight().AlignMiddle().Text(xn.KhamChuyenKhoa.ToString("N0"));
                                    table.Cell().Border(1).AlignRight().AlignMiddle().Text(xn.Tong.ToString("N0"));
                                }
                            }

                            // ===== TOTAL ALL =====
                            var totalAll = new
                            {
                                VienPhi = request.Data.Sum(x => x.VienPhi),
                                DichVu = request.Data.Sum(x => x.DichVu),
                                KhamChuyenKhoa = request.Data.Sum(x => x.KhamChuyenKhoa),
                                Tong = request.Data.Sum(x => x.Tong)
                            };

                            // Cột STT để trống
                            table.Cell().Border(1).AlignCenter().AlignMiddle().Text("");

                            // "TỔNG CỘNG" nằm ở cột Tên XN
                            table.Cell().Border(1).AlignCenter().AlignMiddle().Text("TỔNG CỘNG:").Bold();
                            table.Cell().Border(1).AlignRight().AlignMiddle().Text(totalAll.VienPhi.ToString("N0")).Bold();
                            table.Cell().Border(1).AlignRight().AlignMiddle().Text(totalAll.DichVu.ToString("N0")).Bold();
                            table.Cell().Border(1).AlignRight().AlignMiddle().Text(totalAll.KhamChuyenKhoa.ToString("N0")).Bold();
                            table.Cell().Border(1).AlignRight().AlignMiddle().Text(totalAll.Tong.ToString("N0")).Bold();
                        });


                        // --- ĐÁNH SỐ TRANG ---
                        page.Footer()
                            .AlignRight() // Căn góc phải, có thể đổi AlignCenter hoặc AlignLeft
                            .Text(text =>
                            {
                                text.Span("Trang ").FontSize(9);
                                text.CurrentPageNumber().FontSize(9).Bold();
                                text.Span(" / ").FontSize(9);
                                text.TotalPages().FontSize(9);
                            });
                    });
                });

                var pdfStream = new MemoryStream();
                document.GeneratePdf(pdfStream);
                pdfStream.Position = 0;

                var fileName = $"BaoCaoTongSoXetNghiem_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                return File(pdfStream, "application/pdf", fileName);

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}