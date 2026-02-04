using System;
using System.Collections.Generic;

namespace Proje.Models;

public partial class Cart
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public DateTime CreatedAt { get; set; }
}
