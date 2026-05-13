using System;
using System.Collections.Generic;

namespace Budaairport.Models;

public partial class Jarat
{
    public int Id { get; set; }

    public string Idopont { get; set; } = null!;

    public string Cel { get; set; } = null!;

    public int Tarsasag { get; set; }

    public string Jaratszam { get; set; } = null!;

    public string Terminal { get; set; } = null!;

    public virtual Tarsasag TarsasagNavigation { get; set; } = null!;
}
