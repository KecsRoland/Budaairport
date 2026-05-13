using System;
using System.Collections.Generic;

namespace Budaairport.Models;

public partial class Kiszolgalo
{
    public int Kod { get; set; }

    public string Nev { get; set; } = null!;

    public string Rovidnev { get; set; } = null!;

    public string Tel1 { get; set; } = null!;

    public string Tel2 { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Tarsasag> Tarsasags { get; set; } = new List<Tarsasag>();
}
