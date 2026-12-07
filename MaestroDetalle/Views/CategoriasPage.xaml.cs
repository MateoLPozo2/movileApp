using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle.Views;

public partial class CategoriasPage : ContentPage
{
    private readonly CategoriaRepository _categorias;
    private readonly ProductoRepository _productos;

    public CategoriasPage(CategoriaRepository categorias, ProductoRepository productos)
    {
        InitializeComponent();
        _categorias = categorias;
        _productos = productos;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Lista.ItemsSource = await _categorias.GetAllAsync();
    }

    private async void OnSeleccion(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Categoria c) return;
        Lista.SelectedItem = null;
        await Navigation.PushAsync(new ProductosPage(_categorias, _productos, c));
    }

    private async void OnNuevaClicked(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new CategoriaFormPage(_categorias, null));

    private async void OnEditar(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Categoria c)
            await Navigation.PushAsync(new CategoriaFormPage(_categorias, c));
    }

    private async void OnEliminar(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Categoria c) return;
        var ok = await DisplayAlertAsync("Eliminar categoría",
            $"¿Eliminar “{c.Nombre}” y sus {c.TotalProductos} producto(s)?", "Eliminar", "Cancelar");
        if (!ok) return;
        await _categorias.DeleteAsync(c);
        Lista.ItemsSource = await _categorias.GetAllAsync();
    }
}
