using System;
using System.Collections.Generic;

namespace DorinaDemo;

public partial class Shift
{
    public int Id { get; set; }

    public string Status { get; set; } = null!;

    public DateTime StartShift { get; set; }

    public DateTime EndShift { get; set; }

    public virtual ICollection<ShiftsUser> ShiftsUsers { get; set; } = new List<ShiftsUser>();
}
