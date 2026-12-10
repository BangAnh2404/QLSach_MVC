# QLSach - ASP.NET MVC 5 + Entity Framework 6 (Database First)

## Cách ghép vào project
1. Visual Studio > New Project > **ASP.NET Web Application (.NET Framework)** tên `QLSach` > template **MVC**.
2. Chạy file `QLSach.sql` trong SQL Server để tạo CSDL.
3. Chuột phải thư mục `Models` > Add > New Item > **ADO.NET Entity Data Model** > *EF Designer from database*:
   - Chọn đủ 10 bảng `tbl_*`, **tên context: `QLSachEntities`**, namespace mặc định `QLSach.Models`.
   - Nếu đặt tên context khác: sửa 1 dòng trong `Controllers/BaseController.cs` và `Helpers/DanhMucHelper.cs`.
4. Copy đè/ thêm các thư mục `Controllers`, `Models`, `Helpers`, `Filters`, `Views`, `Content`, và `App_Start/RouteConfig.cs` vào project (xóa các view/controller mẫu thừa của template).
5. Chép ảnh bìa `h1.jpg ... h20.jpg` (và ảnh phụ `h1_1.jpg`, `h1_2.jpg`...) vào `Content/Images/`.
6. Build & chạy. Tài khoản thử: `khach1` / `123456`.

Code **không dùng navigation property** nên không phụ thuộc cách EF đặt tên (tbl_DanhMuc1, tbl_TacGia...).
Bootstrap 5 và jQuery nạp qua CDN (cần Internet), không cần BundleConfig.
