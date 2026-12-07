using SQLite;

namespace MaestroDetalle.Models;

/// <summary>Entidad MAESTRO: una categoría agrupa varios productos.</summary>
[Table("Categorias")]
public class Categoria
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Descripcion { get; set; } = string.Empty;

    // Campos calculados (no se guardan en la tabla)
    [Ignore] public int TotalProductos { get; set; }
    [Ignore] public string Resumen => TotalProductos == 1 ? "1 producto" : $"{TotalProductos} productos";
}
