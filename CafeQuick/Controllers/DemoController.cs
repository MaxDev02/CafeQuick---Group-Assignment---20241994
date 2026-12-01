using CafeQuick.Services;
using Microsoft.AspNetCore.Mvc;
namespace CafeQuick.Controllers;
// Read-only demonstration endpoints; replace with team MVC pages.
public class DemoController(MenuService menu,IOrderService orders):Controller {
 public async Task<IActionResult> Index(string? search,int? category,bool descending=false) => View(await menu.SearchAsync(search,category,descending));
 public async Task<IActionResult> Lazy()=>View("Index",await menu.LazyAsync());
 public async Task<IActionResult> Compare(int id=2) { var sql=await menu.AvailableSqlAsync(id); var linq=await menu.AvailableLinqAsync(id); return Content($"SQL: {string.Join(", ",sql.Select(x=>x.Name))} | LINQ: {string.Join(", ",linq.Select(x=>x.Name))}"); }
 public IActionResult OrderServiceInfo()=>Content(orders.GetType().Name);
}
