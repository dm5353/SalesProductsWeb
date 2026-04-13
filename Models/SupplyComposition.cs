using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class SupplyComposition
{
    public int SupplyCompositionId { get; set; }

    public int? SupplyId { get; set; }

    [Required(ErrorMessage = "Выберите товар")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Введите количество")]
    public int QuantityProduct { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Введите цену покупки")]
    public decimal PurchasePrice { get; set; }

    [ValidateNever]
    public virtual Product Product { get; set; } = null!;

    [ValidateNever]
    public virtual Supply Supply { get; set; } = null!;
}
