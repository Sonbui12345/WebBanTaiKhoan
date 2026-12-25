using System;
using System.ComponentModel.DataAnnotations;

namespace WebBanAcc.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(100)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(200)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0|84|\+84)(3|5|7|8|9)([0-9]{8})$", ErrorMessage = "Số điện thoại Việt Nam không hợp lệ (phải có 10 số, bắt đầu bằng 03, 05, 07, 08, 09)")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string PasswordHash { get; set; }

        [StringLength(50)]
        public string Role { get; set; } = "Customer";

        public decimal Balance { get; set; } = 0;

        public bool IsBanned { get; set; } = false;

        public string? AvatarUrl { get; set; } = "https://i.pravatar.cc/150?u=sonbui";
        public string? CoverUrl { get; set; } = "https://images.unsplash.com/photo-1614850523296-d8c1af93d400?auto=format&fit=crop&w=1200&q=80";

        [StringLength(100)]
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
