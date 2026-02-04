using System;
using System.Collections.Generic;

namespace Proje.Models;

public partial class Product
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public string? Sku { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
