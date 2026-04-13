using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class Shipment
{
    public int ShipmentId { get; set; }

    [Required(ErrorMessage = "Выберите сотрудника")]
    public int? EmployeeId { get; set; }

    [Required(ErrorMessage = "Выберите покупателя")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Выберите дату")]
    public DateOnly Date { get; set; }

    [ValidateNever]
    public virtual Customer Customer { get; set; } = null!;

    [ValidateNever]
    public virtual Employee? Employee { get; set; }

    public virtual IList<ShipmentComposition> ShipmentCompositions { get; set; } = new List<ShipmentComposition>();
}
