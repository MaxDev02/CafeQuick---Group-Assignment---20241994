using System.ComponentModel.DataAnnotations;

namespace CafeQuick.Models;

public class MenuItem
{
    [Key]
    public int MenuItemId { get; set; }

    // Uniqueness is enforced by ApplicationDbContext and the database index.
    [Required(ErrorMessage = "Enter a menu item name.")]
    [StringLength(100, ErrorMessage = "Menu item names cannot exceed 100 characters.")]
    public string Name { get; set; } = "";

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Enter a price between 0.01 and 100000 JMD.")]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;

    // One menu item can appear in many orders.
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
