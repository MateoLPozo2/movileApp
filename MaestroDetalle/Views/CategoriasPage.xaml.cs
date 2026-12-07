using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle.Views;

public partial class CategoriasPage : ContentPage
{
    private readonly AppDatabase _db;

    public CategoriasPage(AppDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Lista.ItemsSource = await _db.GetCategoriasAsync();
    }

    private async void OnSeleccion(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Categoria c) return;
        Lista.SelectedItem = null;
        await Navigation.PushAsync(new CategoriaFormPage(_db, c));
    }

    private async void OnNuevaClicked(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new CategoriaFormPage(_db, null));

    private async void OnEditar(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Categoria c)
            await Navigation.PushAsync(new CategoriaFormPage(_db, c));
    }

    private async void OnEliminar(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Categoria c) return;
        var ok = await DisplayAlertAsync("Eliminar categoría",
            $"¿Eliminar “{c.Nombre}” y sus {c.TotalProductos} producto(s)?", "Eliminar", "Cancelar");
        if (!ok) return;
        await _db.DeleteCategoriaAsync(c);
        Lista.ItemsSource = await _db.GetCategoriasAsync();
    }
}
