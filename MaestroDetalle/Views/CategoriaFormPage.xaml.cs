using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle.Views;

public partial class CategoriaFormPage : ContentPage
{
    private readonly CategoriaRepository _categorias;
    private readonly Categoria _cat;

    public CategoriaFormPage(CategoriaRepository categorias, Categoria? cat)
    {
        InitializeComponent();
        _categorias = categorias;
        _cat = cat ?? new Categoria();
        Title = cat is null ? "Nueva categoría" : "Editar categoría";
        NombreEntry.Text = _cat.Nombre;
        DescEditor.Text = _cat.Descripcion;
        EliminarBtn.IsVisible = cat is not null;
    }

    private async void OnGuardar(object? sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim();
        if (string.IsNullOrEmpty(nombre))
        {
            await DisplayAlertAsync("Validación", "El nombre es obligatorio.", "OK");
            return;
        }
        _cat.Nombre = nombre;
        _cat.Descripcion = DescEditor.Text?.Trim() ?? string.Empty;
        await _categorias.SaveAsync(_cat);
        await Navigation.PopAsync();
    }

    private async void OnEliminar(object? sender, EventArgs e)
    {
        if (!await DisplayAlertAsync("Eliminar", $"¿Eliminar “{_cat.Nombre}” y todos sus productos?", "Eliminar", "Cancelar"))
            return;
        await _categorias.DeleteAsync(_cat);
        await Navigation.PopToRootAsync();
    }
}
