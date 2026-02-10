using System;
using System.Collections.Generic;

namespace DorinaDemo;

public partial class Order
{
    public int Id { get; set; }

    public string Status { get; set; } = null!;

    public DateTime Date { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<OrderDocument> OrderDocuments { get; set; } = new List<OrderDocument>();

    public virtual User User { get; set; } = null!;
}
