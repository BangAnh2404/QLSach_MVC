using System.Web.Mvc;
using QLSach.Models;

namespace QLSach.Controllers
{
    public abstract class BaseController : Controller
    {
        // QLSachEntities = tên DbContext do EF sinh ra (đổi lại nếu bạn đặt tên khác)
        protected QLSachEntities db = new QLSachEntities();

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
