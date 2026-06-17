using System;
using System.Collections.Generic;

namespace OOOODAA.Models;

public partial class Order
{
    public int NumZak { get; set; }

    public string? ArtZak { get; set; }

    public DateOnly? DateZak { get; set; }

    public DateOnly? DateDos { get; set; }

    public int? Pvz { get; set; }

    public string? Fio { get; set; }

    public int? Code { get; set; }

    public string? Status { get; set; }
}
