using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace WebBanAcc.Models
{
    public class AccountProduct
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200)]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }

        [Display(Name = "Hình ảnh (URL)")]
        public string? ImageUrl { get; set; }

        [NotMapped]
        [Display(Name = "Tải ảnh lên")]
        public IFormFile? ImageUpload { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập của tài khoản")]
        [Display(Name = "Tên đăng nhập (Tài khoản)")]
        public string UsernameInfo { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu của tài khoản")]
        [Display(Name = "Mật khẩu (Tài khoản)")]
        public string PasswordInfo { get; set; }

        [Display(Name = "Trạng thái (Đã bán)")]
        public bool IsSold { get; set; } = false;

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}
