using System;
using System.Collections.Generic;

namespace biblioteca.Model;

public partial class Tabla1
{
    public int Id { get; set; }

    public string? Columna1 { get; set; }

    public int? Columna2Fk { get; set; }

    public virtual Tabla2? Columna2FkNavigation { get; set; }
}
