using System.Web.Mvc;
using System.Web.Routing;

namespace QLSach.Filters
{
    /// <summary>Bắt buộc khách hàng đăng nhập (Session["MaKH"]) mới được vào action.</summary>
    public class KhachHangAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext ctx)
        {
            if (ctx.HttpContext.Session["MaKH"] == null)
            {
                ctx.Controller.TempData["Loi"] = "Vui lòng đăng nhập để tiếp tục.";
                ctx.Result = new RedirectToRouteResult(new RouteValueDictionary {
                    { "controller", "TaiKhoan" },
                    { "action", "DangNhap" },
                    { "returnUrl", ctx.HttpContext.Request.RawUrl }
                });
            }
        }
    }
}
