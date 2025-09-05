using ClosedXML.Excel;
using SixOs_Soft_demo_01.Models.M0403_BCXetNghiem.DTO0403;

namespace SixOs_Soft_demo_01.Services.S0403_BCXetNghiem
{
    public class ExportExcelService
    {
        public byte[] ExportXetNghiem(List<BCXetNghiemDto> data, DateTime tuNgay, DateTime denNgay)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("TongKetXetNghiem");
                int row = 1;

                // ===== HEADER BỆNH VIỆN =====
                ws.Row(1).Height = 40; // tăng chiều cao dòng chứa logo

                // Logo (nếu có file logo.png)
                var imagePath = "wwwroot/dist/img/logo.png";
                if (File.Exists(imagePath))
                {
                    var logo = ws.AddPicture(imagePath)
                                 .MoveTo(ws.Cell(2, 1))
                                 .Scale(0.2);
                }


                // Tên bệnh viện
                ws.Cell(1, 3).Value = "BỆNH VIỆN UNG BƯỚU - Cơ sở 1";
                ws.Cell(1, 3).Style.Font.SetBold().Font.SetFontSize(12);

                // Địa chỉ
                ws.Cell(2, 3).Value = "Đ/C: Số 12 Đường 400, P. Tăng Nhơn Phú, TP. HCM";
                ws.Cell(3, 3).Value = "Điện thoại: (028) 36227722 – (028) 38433021";
                ws.Cell(4, 3).Value = "Email: bvubhem@gmail.com";

                // ===== TIÊU ĐỀ =====
                row = 6;
                ws.Cell(row, 2).Value = "BÁO CÁO TỔNG SỐ XÉT NGHIỆM BỆNH NHÂN";
                ws.Range(row, 2, row, 7).Merge().Style
                    .Font.SetBold()
                    .Font.SetFontSize(14)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                row++;

                ws.Cell(row, 2).Value = "Đơn vị thống kê";
                ws.Range(row, 2, row, 7).Merge().Style
                    .Font.SetItalic()
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                row++;

                ws.Cell(row, 2).Value = $"Từ ngày: {tuNgay:dd-MM-yyyy} Đến ngày: {denNgay:dd-MM-yyyy}";
                ws.Range(row, 2, row, 7).Merge().Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                row += 2;

                // ===== TABLE HEADER =====
                string[] headers = { "STT", "Tên XN", "Viện phí", "Dịch vụ", "Khám chuyên gia", "Tổng" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(row, i + 2).Value = headers[i]; // bắt đầu từ cột B
                }

                ws.Range(row, 2, row, headers.Length + 1).Style
                    .Font.SetBold()
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin);

                row++;

                // ===== GROUPED DATA =====
                var groups = data.GroupBy(x => x.TenKhoaPhong);
                int stt = 1;

                foreach (var group in groups)
                {
                    // Dòng nhóm + tổng
                    ws.Cell(row, 2).Value = group.Key;
                    ws.Range(row, 2, row, 3).Merge().Style
                        .Font.SetBold()
                        .Fill.SetBackgroundColor(XLColor.LightBlue)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                        .Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    var groupTotal = new
                    {
                        VienPhi = group.Sum(x => x.VienPhi),
                        DichVu = group.Sum(x => x.DichVu),
                        KhamChuyenKhoa = group.Sum(x => x.KhamChuyenKhoa),
                        Tong = group.Sum(x => x.Tong)
                    };

                    ws.Cell(row, 4).Value = groupTotal.VienPhi;        // Viện phí
                    ws.Cell(row, 5).Value = groupTotal.DichVu;         // Dịch vụ
                    ws.Cell(row, 6).Value = groupTotal.KhamChuyenKhoa; // Khám chuyên khoa
                    ws.Cell(row, 7).Value = groupTotal.Tong;           // Tổng

                    ws.Range(row, 4, row, 7).Style
                        .Font.SetBold()
                        .Fill.SetBackgroundColor(XLColor.LightBlue)
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                        .Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;

                    // Chi tiết xét nghiệm
                    foreach (var xn in group)
                    {
                        ws.Cell(row, 2).Value = stt++;
                        ws.Cell(row, 3).Value = xn.TenXetNghiem;
                        ws.Cell(row, 4).Value = xn.VienPhi;
                        ws.Cell(row, 5).Value = xn.DichVu;
                        ws.Cell(row, 6).Value = xn.KhamChuyenKhoa;
                        ws.Cell(row, 7).Value = xn.Tong;

                        ws.Range(row, 2, row, 7).Style
                            .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                            .Border.SetInsideBorder(XLBorderStyleValues.Thin);

                        row++;
                    }
                }

                // ===== TOTAL ALL =====
                ws.Cell(row, 2).Value = "TỔNG CỘNG:";
                ws.Range(row, 2, row, 3).Merge();

                ws.Cell(row, 4).FormulaA1 = $"SUM(D4:D{row - 1})";
                ws.Cell(row, 5).FormulaA1 = $"SUM(E4:E{row - 1})";
                ws.Cell(row, 6).FormulaA1 = $"SUM(F4:F{row - 1})";
                ws.Cell(row, 7).FormulaA1 = $"SUM(D{row}:F{row})";

                ws.Range(row, 2, row, 7).Style
                    .Font.SetBold()
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin);

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}
