using System.Linq;
using System.Web.Mvc;
using QLSach.Models;

namespace QLSach.Controllers
{
    public class TaiKhoanController : BaseController
    {
        // ================= ĐĂNG NHẬP =================
        public ActionResult DangNhap(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new DangNhapVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(DangNhapVM vm, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(vm);

            var kh = db.tbl_KhachHang.FirstOrDefault(x => x.TenDangNhap == vm.TenDangNhap && x.MatKhau == vm.MatKhau);
            if (kh == null)
            {
                ModelState.AddModelError("", "Sai tên đăng nhập hoặc mật khẩu.");
                return View(vm);
            }

            Session["MaKH"] = kh.MaKH;
            Session["HoTen"] = kh.HoTen;
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        // ================= ĐĂNG KÝ =================
        public ActionResult DangKy()
        {
            return View(new DangKyVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(DangKyVM vm)
        {
            if (db.tbl_KhachHang.Any(x => x.TenDangNhap == vm.TenDangNhap))
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
            if (!ModelState.IsValid) return View(vm);

            var kh = new tbl_KhachHang
            {
                TenDangNhap = vm.TenDangNhap.Trim(),
                MatKhau = vm.MatKhau,       // bài thi: lưu thẳng. Thực tế nên băm (hash) mật khẩu.
                HoTen = vm.HoTen.Trim(),
                Email = vm.Email,
                DienThoai = vm.DienThoai,
                DiaChi = vm.DiaChi
            };
            db.tbl_KhachHang.Add(kh);
            db.SaveChanges();

            Session["MaKH"] = kh.MaKH;
            Session["HoTen"] = kh.HoTen;
            TempData["ThongBao"] = "Đăng ký thành công. Chào mừng " + kh.HoTen + "!";
            return RedirectToAction("Index", "Home");
        }

        // ================= ĐĂNG XUẤT =================
        public ActionResult DangXuat()
        {
            Session.Remove("MaKH");
            Session.Remove("HoTen");
            return RedirectToAction("Index", "Home");
        }
    }
}
