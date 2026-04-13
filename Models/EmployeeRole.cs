using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesProductsWeb.Models;

public partial class EmployeeRole
{
    public int RoleId { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [Display(Name = "Название")]
    public string Name { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
