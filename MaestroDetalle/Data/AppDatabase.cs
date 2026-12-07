using MaestroDetalle.Models;
using SQLite;

namespace MaestroDetalle.Data;

/// <summary>Acceso a la base SQLite local (maestrodetalle.db3).</summary>
public class AppDatabase
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    public static string DbPath => Path.Combine(FileSystem.AppDataDirectory, "maestrodetalle.db3");

    private SQLiteAsyncConnection? _db;

    private async Task<SQLiteAsyncConnection> GetAsync()
    {
        if (_db is not null) return _db;

        _db = new SQLiteAsyncConnection(DbPath, Flags);
        await _db.CreateTableAsync<Categoria>();
        await _db.CreateTableAsync<Producto>();
        await SeedAsync(_db);
        return _db;
    }

    // ---------- MAESTRO: Categorías ----------

    public async Task<List<Categoria>> GetCategoriasAsync()
    {
        var db = await GetAsync();
        var categorias = await db.Table<Categoria>().OrderBy(c => c.Nombre).ToListAsync();
        foreach (var c in categorias)
            c.TotalProductos = await db.Table<Producto>().CountAsync(p => p.CategoriaId == c.Id);
        return categorias;
    }

    public async Task<int> SaveCategoriaAsync(Categoria c)
    {
        var db = await GetAsync();
        return c.Id != 0 ? await db.UpdateAsync(c) : await db.InsertAsync(c);
    }

    /// <summary>Elimina la categoría y, en cascada, todos sus productos.</summary>
    public async Task DeleteCategoriaAsync(Categoria c)
    {
        var db = await GetAsync();
        await db.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Productos WHERE CategoriaId = ?", c.Id);
            conn.Delete(c);
        });
    }

    // ---------- DETALLE: Productos ----------

    public async Task<List<Producto>> GetProductosAsync(int categoriaId)
    {
        var db = await GetAsync();
        return await db.Table<Producto>()
            .Where(p => p.CategoriaId == categoriaId)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<int> SaveProductoAsync(Producto p)
    {
        var db = await GetAsync();
        return p.Id != 0 ? await db.UpdateAsync(p) : await db.InsertAsync(p);
    }

    public async Task<int> DeleteProductoAsync(Producto p)
    {
        var db = await GetAsync();
        return await db.DeleteAsync(p);
    }

    // ---------- Datos iniciales ----------

    private static async Task SeedAsync(SQLiteAsyncConnection db)
    {
        if (await db.Table<Categoria>().CountAsync() > 0) return;

        var datos = new (string Nombre, string Desc, (string, decimal, int)[] Productos)[]
        {
            ("Bebidas", "Gaseosas, jugos y agua", new[] { ("Agua mineral 1L", 0.85m, 48), ("Jugo de naranja", 1.50m, 20), ("Gaseosa cola 2L", 2.10m, 30) }),
            ("Lácteos", "Leche, quesos y yogures", new[] { ("Leche entera 1L", 1.05m, 36), ("Queso fresco", 3.40m, 12) }),
            ("Panadería", "Pan y pastelería del día", new[] { ("Pan integral", 1.80m, 15), ("Croissant", 0.90m, 24), ("Torta de chocolate", 12.50m, 3), ("Galletas de avena", 2.25m, 18) }),
            ("Limpieza", "Productos de aseo del hogar", new[] { ("Detergente 1kg", 4.30m, 10) }),
        };

        foreach (var (nombre, desc, productos) in datos)
        {
            var cat = new Categoria { Nombre = nombre, Descripcion = desc };
            await db.InsertAsync(cat);
            foreach (var (pn, precio, stock) in productos)
                await db.InsertAsync(new Producto { CategoriaId = cat.Id, Nombre = pn, Precio = precio, Stock = stock });
        }
    }
}
