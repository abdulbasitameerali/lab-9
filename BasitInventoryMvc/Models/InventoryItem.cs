using System.ComponentModel.DataAnnotations;

namespace BasitInventoryMvc.Models;

/// <summary>
/// Represents an inventory product record stored in dbo.InventoryItems.
/// </summary>
public class InventoryItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "SKU is required.")]
    [StringLength(30, ErrorMessage = "SKU cannot exceed 30 characters.")]
    [Display(Name = "SKU Code")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Product title is required.")]
    [StringLength(80, ErrorMessage = "Title cannot exceed 80 characters.")]
    [Display(Name = "Product Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Image path or URL is required.")]
    [StringLength(300, ErrorMessage = "Image path cannot exceed 300 characters.")]
    [Display(Name = "Image Path / URL")]
    public string ImageUrl { get; set; } = "/images/products/placeholder.svg";

    [Range(0, 99999999.99, ErrorMessage = "Price must be zero or greater.")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Range(0, 1000000, ErrorMessage = "Quantity must be zero or greater.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(40)]
    public string Status { get; set; } = "Active";

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
