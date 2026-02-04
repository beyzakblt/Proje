using System;
using System.Collections.Generic;

namespace Proje.Models;

public partial class Customer
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Phone { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? Gender { get; set; }

    public DateTime CreatedAt { get; set; }
}
