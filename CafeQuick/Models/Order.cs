using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CafeQuick.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int Quantity { get; set; }

    [Display(Name = "Pickup time")]
    public DateTimeOffset PickupTime { get; set; }

    [Display(Name = "Placed date")]
    public DateTimeOffset PlacedDate { get; set; }

    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Range(1, int.MaxValue, ErrorMessage = "Select a menu item.")]
    public int MenuItemId { get; set; }
    public virtual MenuItem MenuItem { get; set; } = null!;

    // Obtain this ID from the authenticated user, never from an editable form.
    [Required(ErrorMessage = "A student account is required.")]
    public string StudentId { get; set; } = "";
    public virtual IdentityUser Student { get; set; } = null!;

    // OrderService validates future pickup times and pending-only cancellation.
}
