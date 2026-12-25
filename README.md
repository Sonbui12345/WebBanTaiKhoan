# WebBanAcc - ShopSuiBon

Website bán tài khoản game & dịch vụ nạp game xây dựng bằng **ASP.NET Core MVC (.NET 9)** và **SQL Server**.

## Công nghệ sử dụng (Tech Stack)
- **Backend:** C#, ASP.NET Core MVC (.NET 9.0)
- **Database & ORM:** SQL Server, Entity Framework Core 9.0 (Code-First Migrations)
- **Lưu trữ ảnh:** Cloudinary (`CloudinaryDotNet`)
- **Gửi Email:** SMTP (`EmailSender` - hỗ trợ quên mật khẩu / đặt lại mật khẩu)
- **Frontend:** Razor Views, Bootstrap, jQuery

## Tính năng chính
- **Trang chủ & Danh mục tài khoản** (`HomeController`, `AccountsController`): hiển thị, tìm kiếm, quản lý tài khoản game theo danh mục.
- **Giỏ hàng & Thanh toán** (`CartController`): quản lý giỏ hàng bằng Session.
- **Tài khoản người dùng** (`UserController`): đăng ký, đăng nhập, hồ sơ cá nhân, ảnh đại diện/ảnh bìa, quên mật khẩu qua email.
- **Nạp game** (`TopupController`): gửi và quản lý yêu cầu nạp (`TopupRequest`).
- **Tier List nhân vật** (`TierListController`, `AdminTierListController`): xem và quản lý bảng xếp hạng nhân vật (`GameCharacter`, `Tier`).
- **Quản trị Admin** (`AdminController`, `AdminUsersController`, `AdminTierListController`): quản lý người dùng, đơn hàng/inbox, sản phẩm và tier list.

## Hướng dẫn chạy dự án (Local)
1. Sao chép file cấu hình mẫu:
   ```bash
   copy appsettings.example.json appsettings.json
   ```
2. Cập nhật chuỗi kết nối SQL Server, Cloudinary và SMTP trong `appsettings.json`.
3. Đảm bảo dịch vụ SQL Server (`MSSQLSERVER`) đang chạy, sau đó chạy lệnh:
   ```bash
   dotnet restore
   dotnet run --urls "http://localhost:5212"
   ```
   *(Ứng dụng tự động chạy `context.Database.Migrate()` khi khởi động).*
## Giao diện hệ thống
<img width="320" height="145" alt="download" src="https://github.com/user-attachments/assets/1af474e2-419d-4f0f-97b7-78447e21410b" />
<img width="320" height="143" alt="download" src="https://github.com/user-attachments/assets/55ed6147-3ad6-4039-b46c-6b75fe4cc0f5" />
<img width="320" height="144" alt="download" src="https://github.com/user-attachments/assets/d4d9ac0d-125f-4dff-bc96-fa51c452bc95" />
<img width="320" height="144" alt="download" src="https://github.com/user-attachments/assets/52710849-eb6f-4e9b-b1d3-2b524ab8a595" />
<img width="320" height="145" alt="download" src="https://github.com/user-attachments/assets/40d9983d-fe13-4fa6-b42e-bc4f81cea709" />

   
