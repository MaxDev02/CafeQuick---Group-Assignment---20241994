using CafeQuick.Data;
using CafeQuick.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace CafeQuick.Services;
public class MenuService(ApplicationDbContext db, ILogger<MenuService> log) {
 public Task<List<MenuItem>> SearchAsync(string? search, int? category, bool descending=false) {
 var q=db.MenuItems.Include(x=>x.Category).AsNoTracking().AsQueryable();
 if(!string.IsNullOrWhiteSpace(search)) q=q.Where(x=>x.Name.Contains(search));
 if(category.HasValue) q=q.Where(x=>x.CategoryId==category.Value);
 return (descending?q.OrderByDescending(x=>x.Name):q.OrderBy(x=>x.Name)).ToListAsync();
 }
 public Task<List<MenuItem>> AvailableSqlAsync(int category) => db.MenuItems.FromSql($"SELECT * FROM dbo.MenuItems WHERE CategoryId = {category} AND IsAvailable = 1").OrderBy(x=>x.Name).ToListAsync();
 public Task<List<MenuItem>> AvailableLinqAsync(int category) => db.MenuItems.Where(x=>x.CategoryId==category && x.IsAvailable).OrderBy(x=>x.Name).ToListAsync();
 public Task<List<MenuItem>> LazyAsync()=>db.MenuItems.OrderBy(x=>x.Name).ToListAsync();
 public async Task<string?> AddAsync(MenuItem item) {
 db.MenuItems.Add(item);
 try { await db.SaveChangesAsync(); return null; }
 catch(DbUpdateException ex) { db.Entry(item).State=EntityState.Detached; log.LogError(ex,"Menu save failed"); return ex.InnerException is SqlException {Number:2601 or 2627} ? "A menu item with that name already exists." : "Unable to save menu item."; }
 }
}
