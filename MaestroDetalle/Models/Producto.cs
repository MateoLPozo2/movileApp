using SQLite;

namespace MaestroDetalle.Models;

/// <summary>Entidad DETALLE: cada producto pertenece a una categoría (FK CategoriaId).</summary>
[Table("Productos")]
public class Producto
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int CategoriaId { get; set; }

    [NotNull, MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    [Ignore] public decimal Subtotal => Precio * Stock;
    [Ignore] public string PrecioTexto => $"$ {Precio:N2}";
    [Ignore] public string StockTexto => $"Stock: {Stock}";
}
