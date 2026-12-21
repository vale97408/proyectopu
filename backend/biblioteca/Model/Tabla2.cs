using System;
using System.Collections.Generic;

namespace biblioteca.Model;

public partial class Tabla2
{
    public int Id { get; set; }

    public string? Columna1 { get; set; }

    public virtual ICollection<Tabla1> Tabla1s { get; set; } = new List<Tabla1>();
}
