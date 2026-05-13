using System;
using System.Collections.Generic;

namespace Budaairport.Models;

public partial class Tarsasag
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public string Iata { get; set; } = null!;

    public string Orszag { get; set; } = null!;

    public int Kiszolgalokod { get; set; }

    public virtual ICollection<Jarat> Jarats { get; set; } = new List<Jarat>();

    public virtual Kiszolgalo KiszolgalokodNavigation { get; set; } = null!;
}
