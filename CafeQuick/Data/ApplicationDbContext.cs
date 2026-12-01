using CafeQuick.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace CafeQuick.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options) {
 public DbSet<Category> Categories => Set<Category>();
 public DbSet<MenuItem> MenuItems => Set<MenuItem>();
 public DbSet<Order> Orders => Set<Order>();
 protected override void OnModelCreating(ModelBuilder b) {
 base.OnModelCreating(b);
 b.Entity<MenuItem>().HasIndex(x=>x.Name).IsUnique();
 b.Entity<MenuItem>().Property(x=>x.Price).HasPrecision(10,2);
 b.Entity<MenuItem>().HasOne(x=>x.Category).WithMany(x=>x.MenuItems).HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Order>().HasOne(x=>x.MenuItem).WithMany(x=>x.Orders).HasForeignKey(x=>x.MenuItemId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Order>().HasOne(x=>x.Student).WithMany().HasForeignKey(x=>x.StudentId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Category>().HasData(new Category{CategoryId=1,Name="Breakfast"},new Category{CategoryId=2,Name="Lunch"},new Category{CategoryId=3,Name="Drinks"});
 b.Entity<MenuItem>().HasData(new { MenuItemId = 1, Name = "Ackee and Saltfish", Price = 650m, CategoryId = 1, IsAvailable = true }, new { MenuItemId = 2, Name = "Jerk Chicken", Price = 850m, CategoryId = 2, IsAvailable = true }, new { MenuItemId = 3, Name = "Sorrel", Price = 250m, CategoryId = 3, IsAvailable = true });

    }
}
