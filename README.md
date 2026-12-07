# Maestro-Detalle con .NET MAUI + SQLite

App móvil Android en .NET MAUI (.NET 10) que implementa un **Maestro-Detalle** persistido en **SQLite**:

- **Maestro – Categorías:** listado con conteo de productos; crear, editar y eliminar (eliminación en cascada).
- **Detalle – Productos:** al tocar una categoría se muestran sus productos con cabecera del maestro y totales (unidades y valor de inventario); crear, editar y eliminar.

## Estructura

| Carpeta | Contenido |
|---|---|
| `MaestroDetalle/Models` | `Categoria` (maestro) y `Producto` (detalle, FK `CategoriaId`) |
| `MaestroDetalle/Data` | `Database`: conexión `sqlite-net-pcl`, esquema versionado (`PRAGMA user_version`) y datos iniciales · `CategoriaRepository` y `ProductoRepository`: CRUD por entidad, cascada y conteo con `GROUP BY` |
| `MaestroDetalle/Views` | `CategoriasPage`, `CategoriaFormPage`, `ProductosPage`, `ProductoFormPage` |

La base se crea en `FileSystem.AppDataDirectory/maestrodetalle.db3`.

## Fases del desarrollo (commits)

1. Proyecto base .NET MAUI (solo Android)
2. Modelos y capa de datos SQLite
3. Maestro: listado y CRUD de categorías
4. Detalle: productos por categoría, CRUD y totales
5. Ajustes finales y documentación
6. Repositorio por entidad, esquema versionado y conteo con GROUP BY

## Ejecutar

Requisitos: .NET 10 SDK con el workload `maui-android`, JDK 21 y Android SDK con un emulador.

```bash
dotnet workload install maui-android
cd MaestroDetalle
dotnet build -t:Run -f net10.0-android
```
