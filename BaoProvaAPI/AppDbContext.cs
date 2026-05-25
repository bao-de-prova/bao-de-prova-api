using Microsoft.EntityFrameworkCore;
using BaoProvaAPI.Models;

namespace BaoProvaAPI{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<UserData> UserDataRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Name).IsRequired().HasMaxLength(150);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<UserData>(entity =>
            {
                entity.HasKey(ud => new { ud.UserId, ud.QuestionId, ud.Timestamp });
                entity.Property(ud => ud.Timestamp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            });
        }
    }
}