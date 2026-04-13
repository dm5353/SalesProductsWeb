using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class Product
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Введите название")]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [Required(ErrorMessage = "Введите цену покупки")]
    public decimal PurchasePrice { get; set; }

    [Required(ErrorMessage = "Введите цену продажи")]
    public decimal SalePrice { get; set; }

    [Required(ErrorMessage = "Введите номер полки")]
    public int ShelfNumber { get; set; }

    [Required(ErrorMessage = "Введите количество на складе")]
    public int QuantityWarehouse { get; set; }

    public virtual ICollection<ShipmentComposition> ShipmentCompositions { get; set; } = new List<ShipmentComposition>();

    public virtual ICollection<SupplyComposition> SupplyCompositions { get; set; } = new List<SupplyComposition>();
}
