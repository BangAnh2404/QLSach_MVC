using System.Collections.Generic;

namespace QLSach.Models
{
    public class ChiTietSanPhamVM
    {
        public tbl_SanPham SanPham { get; set; }
        public tbl_NhaXuatBan NXB { get; set; }
        public List<tbl_DanhMuc> DuongDan { get; set; }      // breadcrumb
        public List<string> TacGia { get; set; }             // quan hệ n-n
        public List<tbl_HinhAnh> HinhPhu { get; set; }       // nhiều hình
        public List<tbl_LoaiBia> LoaiBia { get; set; }       // tùy chọn giỏ hàng
    }
}
