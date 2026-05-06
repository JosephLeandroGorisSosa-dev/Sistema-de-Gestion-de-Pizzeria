using System;
using System.Collections.Generic;

namespace PizzaSoft.Data.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public int? IdCategoria { get; set; }

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    public virtual Categoria? IdCategoriaNavigation { get; set; }
}
