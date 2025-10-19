namespace QL_BanSach.Models
{
    public class Book
    {
        public int MaSach { get; set; }
        public string TenSach { get; set; }
        public decimal GiaBan { get; set; }
        public string? MoTa { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public string? AnhBia { get; set; }
        public int? SoLuongTon { get; set; }

        // Các thuộc tính này dùng để hiển thị thông tin JOIN từ bảng khác
        public string? TenChuDe { get; set; }
        public string? TenNXB { get; set; }
    }
}