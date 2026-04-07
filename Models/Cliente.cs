using System;
using System.Collections.Generic;

namespace FacturacionWeb.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public string Domicilio { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
