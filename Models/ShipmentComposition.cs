using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class ShipmentComposition
{
    public int ShipmentCompositionId { get; set; }

    public int ShipmentId { get; set; }

    [Required(ErrorMessage = "Выберите товар")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Введите количество")]
    public int QuantityProduct { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Введите цену покупки")]
    public decimal SalePrice { get; set; }

    [ValidateNever]
    public virtual Product Product { get; set; } = null!;

    [ValidateNever]
    public virtual Shipment Shipment { get; set; } = null!;
}
