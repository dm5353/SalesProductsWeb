using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Введите название")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Введите номер телефона (только цифры без +7)")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Номер должен содержать ровно 10 цифр")]
    public string PhoneNumber { get; set; } = null!;

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    public string PhoneNumberString => 
        $"+7 ({PhoneNumber.Substring(0, 3)}) {PhoneNumber.Substring(3, 3)}-{PhoneNumber.Substring(6, 2)}-{PhoneNumber.Substring(8, 2)}";
}
