using CafeQuick.Data;
using CafeQuick.Models;
using CafeQuick.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
public class OrderServiceTests {
 private static ApplicationDbContext Db()=>new(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
 private static OrderService Service(ApplicationDbContext db)=>new(db,TimeProvider.System,NullLogger<OrderService>.Instance);
 [Fact] public async Task PastPickupRejected(){using var db=Db(); var result=await Service(db).PlaceAsync("s",1,1,DateTimeOffset.UtcNow.AddHours(-1)); Assert.False(result.Success); Assert.Empty(db.Orders);}
 [Fact] public async Task InvalidQuantityRejected(){using var db=Db(); Assert.False((await Service(db).PlaceAsync("s",1,0,DateTimeOffset.UtcNow.AddHours(1))).Success);}
 [Fact] public async Task ValidOrderSaved(){using var db=Db(); db.Users.Add(new IdentityUser{Id="s",UserName="student"}); db.MenuItems.Add(new MenuItem{MenuItemId=1,Name="Lunch",Price=500,CategoryId=1}); await db.SaveChangesAsync(); var result=await Service(db).PlaceAsync("s",1,2,DateTimeOffset.UtcNow.AddHours(1)); Assert.True(result.Success); Assert.Equal(OrderStatus.Pending,(await db.Orders.SingleAsync()).Status);}
 [Fact] public async Task OtherStudentCannotCancel(){using var db=Db(); db.Orders.Add(new Order{StudentId="s",Quantity=1,Status=OrderStatus.Pending}); await db.SaveChangesAsync(); Assert.False((await Service(db).CancelAsync("other",1)).Success);}
}
