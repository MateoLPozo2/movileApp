using MaestroDetalle.Models;
using SQLite;

namespace MaestroDetalle.Data;

/// <summary>
/// Dueño de la conexión SQLite (maestrodetalle.db3) y del esquema versionado.
/// Equivale a un SQLiteOpenHelper: crea las tablas y aplica migraciones según
/// <c>PRAGMA user_version</c>.
/// </summary>
public class Database
{
    /// <summary>Versión actual del esquema. Súbela al agregar un paso en <see cref="MigrarAsync"/>.</summary>
    public const int VersionEsquema = 1;

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    public static string DbPath => Path.Combine(FileSystem.AppDataDirectory, "maestrodetalle.db3");

    private readonly SemaphoreSlim _init = new(1, 1);
    private SQLiteAsyncConnection? _conn;

    /// <summary>Devuelve la conexión, abriéndola y migrándola una sola vez.</summary>
    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_conn is not null) return _conn;

        await _init.WaitAsync();
        try
        {
            if (_conn is not null) return _conn;
            var conn = new SQLiteAsyncConnection(DbPath, Flags);
            await MigrarAsync(conn);
            _conn = conn;
            return conn;
        }
        finally
        {
            _init.Release();
        }
    }

    /// <summary>Aplica en orden los pasos pendientes desde la versión guardada en el archivo.</summary>
    private static async Task MigrarAsync(SQLiteAsyncConnection conn)
    {
        var version = await conn.ExecuteScalarAsync<int>("PRAGMA user_version");

        if (version < 1)
        {
            await conn.CreateTableAsync<Categoria>();
            await conn.CreateTableAsync<Producto>();
            await SembrarAsync(conn);
        }

        // Ejemplo de un paso futuro:
        // if (version < 2)
        //     await conn.ExecuteAsync("ALTER TABLE Productos ADD COLUMN Codigo TEXT");

        if (version != VersionEsquema)
            await conn.ExecuteAsync($"PRAGMA user_version = {VersionEsquema}");
    }

    /// <summary>Datos iniciales, solo si la base está vacía.</summary>
    private static async Task SembrarAsync(SQLiteAsyncConnection conn)
    {
        if (await conn.Table<Categoria>().CountAsync() > 0) return;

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
            await conn.InsertAsync(cat);
            foreach (var (pn, precio, stock) in productos)
                await conn.InsertAsync(new Producto { CategoriaId = cat.Id, Nombre = pn, Precio = precio, Stock = stock });
        }
    }
}
