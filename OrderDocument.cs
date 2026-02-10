using System;
using System.Collections.Generic;

namespace DorinaDemo;

public partial class OrderDocument
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int DocumentId { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
