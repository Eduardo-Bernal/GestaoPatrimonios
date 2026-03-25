using System;
using System.Collections.Generic;

namespace GestaoDePatrimonio.Domains;

public partial class TipoUsuario
{
    public Guid TipoUsuarioID { get; set; }

    public string NomeTipo { get; set; } = null!;

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
