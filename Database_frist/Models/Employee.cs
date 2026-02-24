using System;
using System.Collections.Generic;

namespace Database_frist.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public decimal? Salary { get; set; }
}
