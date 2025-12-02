using Microsoft.EntityFrameworkCore;
using Models;

namespace DAL;

public class LoginDbContext: DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Authorization> Authentications { get; set; }

    public LoginDbContext(DbContextOptions options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 配置 User 實體
        modelBuilder.Entity<User>(entity =>
        {
            // 配置繼承的 Id 欄位為自動增長
            entity.Property(u => u.Id)
                .ValueGeneratedOnAdd()
                .IsRequired();

            // 配置其他欄位
            entity.Property(u => u.UserId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.UserName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(u => u.Password)
                .HasMaxLength(500)
                .IsRequired();

            // 配置多對多關係
            entity.HasMany(u => u.Authentications)
                .WithMany(a => a.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserAuthentication",
                    j => j
                        .HasOne<Authorization>()
                        .WithMany()
                        .HasForeignKey("AuthenticationId")
                        .HasConstraintName("FK_UserAuthentication_Authentication")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<User>()
                        .WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK_UserAuthentication_User")
                        .OnDelete(DeleteBehavior.ClientCascade));
        });

        // 配置 Authentication 實體
        modelBuilder.Entity<Authorization>(entity =>
        {
            // 配置繼承的 Id 欄位為自動增長
            entity.Property(a => a.Id)
                .ValueGeneratedOnAdd()
                .IsRequired();

            // 配置其他欄位
            entity.Property(a => a.AuthenticationId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.Action)
                .HasMaxLength(100)
                .IsRequired();
        });

        // 種子資料 - Users
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                UserId = "admin001",
                UserName = "系統管理員",
                Password = "hashed_password_123" // 實際應用中應使用雜湊密碼
            },
            new User
            {
                Id = 2,
                UserId = "user001",
                UserName = "Chang",
                Password = "hashed_password_456"
            },
            new User
            {
                Id = 3,
                UserId = "user002",
                UserName = "Lee",
                Password = "hashed_password_789"
            }
        );

        // 種子資料 - Authentications
        modelBuilder.Entity<Authorization>().HasData(
            new Authorization
            {
                Id = 1,
                AuthenticationId = "auth001",
                Action = "/Read"
            },
            new Authorization
            {
                Id = 2,
                AuthenticationId = "auth002",
                Action = "/Write"
            },
            new Authorization
            {
                Id = 3,
                AuthenticationId = "auth003",
                Action = "/Delete"
            },
            new Authorization
            {
                Id = 4,
                AuthenticationId = "auth004",
                Action = "/Admin"
            },

            new Authorization
            {
                Id = 5,
                AuthenticationId = "auth005",
                Action = "/Weatherforecast"
            }
        );

        // 種子資料 - 多對多關係
        modelBuilder.Entity("UserAuthentication").HasData(
            new { UserId = 1, AuthenticationId = 1 },
            new { UserId = 1, AuthenticationId = 2 },
            new { UserId = 1, AuthenticationId = 3 },
            new { UserId = 1, AuthenticationId = 4 }, // 管理員有所有權限
            new { UserId = 2, AuthenticationId = 1 },
            new { UserId = 2, AuthenticationId = 2 },
            new { UserId = 1, AuthenticationId = 5 }
        );

        base.OnModelCreating(modelBuilder);
    }
}
