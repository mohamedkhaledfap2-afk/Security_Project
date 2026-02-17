using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Security_project.Model.Entities;
using Security_project.Models.Entities;

namespace Security_project.Data
{
    public class AppDbContext : IdentityDbContext<Appuser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<Appuser> appusers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<RefreshToken>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(r => r.USER)
                .WithMany(u => u.refreshTokens)
                .HasForeignKey(r => r.userId)
                .IsRequired();
        }
    }
}
