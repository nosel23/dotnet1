using System;
using System.Collections.Generic;

namespace KTHP.Models;

public partial class KhoaKham
{
    public string Makhoa { get; set; } = null!;

    public string? Tenkhoa { get; set; }

    public virtual ICollection<BenhNhan> BenhNhans { get; set; } = new List<BenhNhan>();
}
