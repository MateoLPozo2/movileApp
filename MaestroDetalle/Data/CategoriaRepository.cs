using MaestroDetalle.Models;

namespace MaestroDetalle.Data;

/// <summary>CRUD del MAESTRO (tabla Categorias).</summary>
public class CategoriaRepository(Database database)
{
    /// <summary>Fila auxiliar para el conteo agrupado de productos.</summary>
    public sealed class ConteoPorCategoria
    {
        public int CategoriaId { get; set; }
        public int Total { get; set; }
    }

    /// <summary>Categorías con su número de productos, usando una sola consulta GROUP BY.</summary>
    public async Task<List<Categoria>> GetAllAsync()
    {
        var db = await database.GetConnectionAsync();
        var categorias = await db.Table<Categoria>().OrderBy(c => c.Nombre).ToListAsync();
        var conteos = await db.QueryAsync<ConteoPorCategoria>(
            "SELECT CategoriaId, COUNT(*) AS Total FROM Productos GROUP BY CategoriaId");

        var porId = conteos.ToDictionary(c => c.CategoriaId, c => c.Total);
        foreach (var c in categorias)
            c.TotalProductos = porId.GetValueOrDefault(c.Id);
        return categorias;
    }

    public async Task<int> SaveAsync(Categoria c)
    {
        var db = await database.GetConnectionAsync();
        return c.Id != 0 ? await db.UpdateAsync(c) : await db.InsertAsync(c);
    }

    /// <summary>Elimina la categoría y, en cascada, todos sus productos (en una transacción).</summary>
    public async Task DeleteAsync(Categoria c)
    {
        var db = await database.GetConnectionAsync();
        await db.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Productos WHERE CategoriaId = ?", c.Id);
            conn.Delete(c);
        });
    }
}
