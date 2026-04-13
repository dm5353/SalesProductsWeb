using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class Supply
{
    public int SupplyId { get; set; }

    [Required(ErrorMessage = "Выберите поставщика")]
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Выберите сотрудника")]
    public int? EmployeeId { get; set; }

    [Required(ErrorMessage = "Выберите дату")]
    public DateOnly Date { get; set; }

    [ValidateNever]
    public virtual Employee? Employee { get; set; }

    [ValidateNever]
    public virtual Supplier Supplier { get; set; } = null!;

    public virtual IList<SupplyComposition> SupplyCompositions { get; set; } = new List<SupplyComposition>();
}
