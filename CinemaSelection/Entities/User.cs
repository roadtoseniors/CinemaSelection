using System;
using System.Collections.Generic;

namespace CinemaSelection.Entities;

public partial class User
{
    public int Id { get; set; }

    public string? SerialUser { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int? Role { get; set; }

    public int? IsManager { get; set; }

    public int? IsEngineer { get; set; }

    public int? IsOperator { get; set; }

    public virtual Role? RoleNavigation { get; set; }
}
