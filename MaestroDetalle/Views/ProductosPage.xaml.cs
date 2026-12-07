using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle.Views;

public partial class ProductosPage : ContentPage
{
    private readonly CategoriaRepository _categorias;
    private readonly ProductoRepository _productos;
    private readonly Categoria _cat;

    public ProductosPage(CategoriaRepository categorias, ProductoRepository productos, Categoria cat)
    {
        InitializeComponent();
        _categorias = categorias;
        _productos = productos;
        _cat = cat;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RecargarAsync();
    }

    private async Task RecargarAsync()
    {
        NombreLabel.Text = _cat.Nombre;
        DescLabel.Text = _cat.Descripcion;
        DescLabel.IsVisible = !string.IsNullOrWhiteSpace(_cat.Descripcion);

        var productos = await _productos.GetByCategoriaAsync(_cat.Id);
        Lista.ItemsSource = productos;
        ConteoLabel.Text = $"{productos.Count} producto(s) · {productos.Sum(p => p.Stock)} unidades";
        TotalLabel.Text = $"Inventario: $ {productos.Sum(p => p.Subtotal):N2}";
    }

    private async void OnSeleccion(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Producto p) return;
        Lista.SelectedItem = null;
        await Navigation.PushAsync(new ProductoFormPage(_productos, _cat, p));
    }

    private async void OnNuevoClicked(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new ProductoFormPage(_productos, _cat, null));

    private async void OnEditarCategoria(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new CategoriaFormPage(_categorias, _cat));

    private async void OnEliminar(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Producto p) return;
        if (!await DisplayAlertAsync("Eliminar producto", $"¿Eliminar “{p.Nombre}”?", "Eliminar", "Cancelar"))
            return;
        await _productos.DeleteAsync(p);
        await RecargarAsync();
    }
}
