using System.Linq;
using System.Web.Mvc;
using QLSach.Helpers;

namespace QLSach.Controllers
{
    /// <summary>Các child action cho layout: menu ngang, bộ lọc bên trái, form tìm kiếm nâng cao.</summary>
    public class DanhMucController : BaseController
    {
        [ChildActionOnly]
        public ActionResult MenuNgang()
        {
            return PartialView(DanhMucHelper.BuildTree(db));
        }

        [ChildActionOnly]
        public ActionResult LocSidebar()
        {
            int id;
            ViewBag.MaDMChon = int.TryParse(Request["MaDM"], out id) ? (int?)id : null;
            return PartialView(DanhMucHelper.BuildTree(db));
        }

        [ChildActionOnly]
        public ActionResult TimKiemNangCao()
        {
            ViewBag.DanhMuc = DanhMucHelper.DanhSachChon(db);
            ViewBag.NXB = new SelectList(db.tbl_NhaXuatBan.OrderBy(x => x.TenNXB).ToList(), "MaNXB", "TenNXB");
            return PartialView();
        }
    }
}
