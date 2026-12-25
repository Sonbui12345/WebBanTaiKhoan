using Microsoft.EntityFrameworkCore;
using WebBanAcc.Models;

namespace WebBanAcc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<AccountProduct> AccountProducts { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<TopupRequest> TopupRequests { get; set; }
        public DbSet<Tier> Tiers { get; set; }
        public DbSet<GameCharacter> GameCharacters { get; set; }
    }
}
