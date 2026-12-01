using System.ComponentModel.DataAnnotations;

namespace CafeQuick.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Enter a category name.")]
    [StringLength(60, ErrorMessage = "Category names cannot exceed 60 characters.")]
    public string Name { get; set; } = "";

    // One category contains many menu items. Virtual enables lazy loading.
    public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
