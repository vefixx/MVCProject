using Microsoft.EntityFrameworkCore;
using MVCProject.Entities;

namespace MVCProject.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        Database.EnsureCreated();
        Database.Migrate();
    }
    
    public DbSet<Advertisement> Advertisements { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Image> Images { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
        });
        
        // Adv
        modelBuilder.Entity<Advertisement>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.HasOne(a => a.User)
                .WithMany(u => u.Advertisements)
                .HasForeignKey(a => a.UserId)
                .IsRequired();

            entity.HasMany(a => a.Images)
                .WithOne(i => i.Advertisement)
                .HasForeignKey(i => i.AdvertisementId)
                .IsRequired();
        });
        
        // Image
        modelBuilder.Entity<Image>(entity =>
        {
            entity.HasKey(i => i.Id);
        });
    }
}