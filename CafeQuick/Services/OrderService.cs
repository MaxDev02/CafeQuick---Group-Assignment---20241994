using CafeQuick.Data;
using CafeQuick.Models;
using Microsoft.EntityFrameworkCore;
namespace CafeQuick.Services;
public record OrderResult(bool Success,string Message,int? OrderId=null);
public interface IOrderService {
 Task<OrderResult> PlaceAsync(string studentId,int menuItemId,int quantity,DateTimeOffset pickup);
 Task<OrderResult> CancelAsync(string studentId,int orderId);
}
public class OrderService(ApplicationDbContext db, TimeProvider clock, ILogger<OrderService> log):IOrderService {
 public async Task<OrderResult> PlaceAsync(string studentId,int menuItemId,int quantity,DateTimeOffset pickup) {
 var now=clock.GetUtcNow();
 if(pickup<=now) return new(false,"Pickup must be in the future.");
 if(quantity<1 || quantity>100) return new(false,"Quantity must be between 1 and 100.");
 if(!await db.Users.AnyAsync(x=>x.Id==studentId)) return new(false,"Student account not found.");
 var item=await db.MenuItems.FindAsync(menuItemId);
 if(item is null || !item.IsAvailable) return new(false,"Menu item unavailable.");
 var order=new Order{StudentId=studentId,MenuItemId=menuItemId,Quantity=quantity,PickupTime=pickup.ToUniversalTime(),PlacedDate=now,Status=OrderStatus.Pending};
 db.Orders.Add(order);
 try { await db.SaveChangesAsync(); return new(true,"Order placed.",order.OrderId); }
 catch(DbUpdateException ex) { db.Entry(order).State=EntityState.Detached; log.LogError(ex,"Order save failed"); return new(false,"Unable to place order."); }
 }
 public async Task<OrderResult> CancelAsync(string studentId,int orderId) {
 var order=await db.Orders.SingleOrDefaultAsync(x=>x.OrderId==orderId && x.StudentId==studentId);
 if(order is null || order.Status!=OrderStatus.Pending) return new(false,"Pending order not found.");
 order.Status=OrderStatus.Cancelled;
 try { await db.SaveChangesAsync(); return new(true,"Order cancelled.",orderId); }
 catch(DbUpdateException ex) { db.Entry(order).State=EntityState.Detached; log.LogError(ex,"Cancellation failed"); return new(false,"Unable to cancel order."); }
 }
}
