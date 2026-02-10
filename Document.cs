using System;
using System.Collections.Generic;

namespace DorinaDemo;

public partial class Document
{
    public int Id { get; set; }

    public string Address { get; set; } = null!;

    public string FioClient { get; set; } = null!;

    public string PayForms { get; set; } = null!;

    public virtual ICollection<OrderDocument> OrderDocuments { get; set; } = new List<OrderDocument>();
}
