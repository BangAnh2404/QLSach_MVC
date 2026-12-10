using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace QLSach.Models
{
    /// <summary>Model dùng để sinh control tự động (EditorFor) cho form thêm sách.</summary>
    public class SanPhamCreateVM
    {
        [Required(ErrorMessage = "Nhập tên sách")]
        [StringLength(200, ErrorMessage = "Tối đa 200 ký tự")]
        [Display(Name = "Tên sách")]
        public string TenSP { get; set; }

        [Required(ErrorMessage = "Chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int? MaDM { get; set; }

        [Required(ErrorMessage = "Chọn nhà xuất bản")]
        [Display(Name = "Nhà xuất bản")]
        public int? MaNXB { get; set; }

        [Required(ErrorMessage = "Nhập giá bán")]
        [Range(0, 100000000, ErrorMessage = "Giá không hợp lệ")]
        [Display(Name = "Giá bán (₫)")]
        public decimal? GiaBan { get; set; }

        [Required(ErrorMessage = "Nhập số lượng tồn")]
        [Range(0, 100000, ErrorMessage = "Số lượng không hợp lệ")]
        [Display(Name = "Số lượng tồn")]
        public int? SoLuongTon { get; set; }

        [Range(1000, 2100, ErrorMessage = "Năm không hợp lệ")]
        [Display(Name = "Năm xuất bản")]
        public int? NamXuatBan { get; set; }

        [Range(1, 10000, ErrorMessage = "Số trang không hợp lệ")]
        [Display(Name = "Số trang")]
        public int? SoTrang { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Mô tả")]
        public string MoTa { get; set; }

        [Display(Name = "Tác giả (giữ Ctrl để chọn nhiều)")]
        public int[] MaTG { get; set; }

        [Display(Name = "Ảnh bìa")]
        public HttpPostedFileBase AnhBiaFile { get; set; }

        [Display(Name = "Hình phụ (chọn nhiều file)")]
        public IEnumerable<HttpPostedFileBase> HinhPhuFiles { get; set; }
    }
}
