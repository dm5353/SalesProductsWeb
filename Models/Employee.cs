using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesProductsWeb.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Введите ФИО")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "Введите логин")]
    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? RoleId { get; set; }

    public virtual EmployeeRole? Role { get; set; }

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();

    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    [NotMapped]
    [Required(ErrorMessage = "Введите пароль")]
    public string Password { get; set; } = string.Empty;
}
