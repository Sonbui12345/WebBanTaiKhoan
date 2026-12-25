using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanAcc.Models
{
    public class TopupRequest
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser? User { get; set; }

        [Required]
        [StringLength(100)]
        public string GameType { get; set; } = "Honkai: Star Rail";

        [Required]
        [StringLength(500)]
        public string PackageName { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        [StringLength(100)]
        public string UID { get; set; }

        [Required]
        [StringLength(200)]
        public string CharacterName { get; set; }

        [StringLength(200)]
        public string? Password { get; set; }

        [Required]
        [StringLength(50)]
        public string Server { get; set; }

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        public string? Note { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Rejected

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
