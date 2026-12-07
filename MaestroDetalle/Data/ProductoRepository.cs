using MaestroDetalle.Models;

namespace MaestroDetalle.Data;

/// <summary>CRUD del DETALLE (tabla Productos).</summary>
public class ProductoRepository(Database database)
{
    public async Task<List<Producto>> GetByCategoriaAsync(int categoriaId)
    {
        var db = await database.GetConnectionAsync();
        return await db.Table<Producto>()
            .Where(p => p.CategoriaId == categoriaId)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<int> SaveAsync(Producto p)
    {
        var db = await database.GetConnectionAsync();
        return p.Id != 0 ? await db.UpdateAsync(p) : await db.InsertAsync(p);
    }

    public async Task<int> DeleteAsync(Producto p)
    {
        var db = await database.GetConnectionAsync();
        return await db.DeleteAsync(p);
    }
}
