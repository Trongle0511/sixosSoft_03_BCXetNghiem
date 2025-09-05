
using System.ComponentModel.DataAnnotations.Schema;

namespace SixOs_Soft_demo_01.Models.M0403_BCXetNghiem
{
    [Table("T0403_BCTongSoXetNghiem")]
    public class M0403_BCXetNghiem
    {
        public string? MaKhoaPhong { get; set; }
        public string? TenKhoaPhong { get; set; }
        public string? TenXetNghiem { get; set; }
        public int VienPhi { get; set; }
        public int DichVu { get; set; }
        public int KhamChuyenKhoa { get; set; }
        public int Tong { get; set; }
    }
}
