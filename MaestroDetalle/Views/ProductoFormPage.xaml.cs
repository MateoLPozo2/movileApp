using System.Globalization;
using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle.Views;

public partial class ProductoFormPage : ContentPage
{
    private readonly ProductoRepository _productos;
    private readonly Producto _prod;

    public ProductoFormPage(ProductoRepository productos, Categoria cat, Producto? prod)
    {
        InitializeComponent();
        _productos = productos;
        _prod = prod ?? new Producto { CategoriaId = cat.Id };
        Title = prod is null ? "Nuevo producto" : "Editar producto";
        CategoriaLabel.Text = $"Categoría: {cat.Nombre}";
        NombreEntry.Text = _prod.Nombre;
        PrecioEntry.Text = prod is null ? "" : _prod.Precio.ToString("0.00", CultureInfo.InvariantCulture);
        StockEntry.Text = prod is null ? "" : _prod.Stock.ToString(CultureInfo.InvariantCulture);
        EliminarBtn.IsVisible = prod is not null;
    }

    private async void OnGuardar(object? sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim();
        var precioTxt = (PrecioEntry.Text ?? "").Replace(',', '.');

        if (string.IsNullOrEmpty(nombre))
        {
            await DisplayAlertAsync("Validación", "El nombre es obligatorio.", "OK");
            return;
        }
        if (!decimal.TryParse(precioTxt, NumberStyles.Number, CultureInfo.InvariantCulture, out var precio) || precio < 0)
        {
            await DisplayAlertAsync("Validación", "Ingresa un precio válido.", "OK");
            return;
        }
        if (!int.TryParse(StockEntry.Text, out var stock) || stock < 0)
        {
            await DisplayAlertAsync("Validación", "Ingresa un stock válido (entero ≥ 0).", "OK");
            return;
        }

        _prod.Nombre = nombre;
        _prod.Precio = precio;
        _prod.Stock = stock;
        await _productos.SaveAsync(_prod);
        await Navigation.PopAsync();
    }

    private async void OnEliminar(object? sender, EventArgs e)
    {
        if (!await DisplayAlertAsync("Eliminar", $"¿Eliminar “{_prod.Nombre}”?", "Eliminar", "Cancelar"))
            return;
        await _productos.DeleteAsync(_prod);
        await Navigation.PopAsync();
    }
}
