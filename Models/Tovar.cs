using System;
using System.Collections.Generic;

namespace OOOODAA.Models;

public partial class Tovar
{
    public int Id { get; set; }

    public string? Art { get; set; }

    public string? Name { get; set; }

    public string? Ed { get; set; }

    public int? Price { get; set; }

    public string? Post { get; set; }

    public string? Proiz { get; set; }

    public string? Category { get; set; }

    public int? Discount { get; set; }

    public int? KolVo { get; set; }

    public string? Opisanie { get; set; }

    public string? Photo { get; set; }
}
