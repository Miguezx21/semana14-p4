using semana14_p4.Models;

namespace semana14_p4;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarMedicamentos();
    }

    private async Task CargarMedicamentos()
    {
        medicamentosView.ItemsSource =
            await App.Database.GetMedicamentosAsync();
    }

    private async void OnAgregarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegistroPage());
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        var medicamento =
            (sender as Button)?.CommandParameter as Medicamento;

        if (medicamento != null)
        {
            await Navigation.PushAsync(
                new RegistroPage(medicamento));
        }
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        var medicamento =
            (sender as Button)?.CommandParameter as Medicamento;

        if (medicamento == null) return;

        bool confirmar = await DisplayAlert(
            "Confirmar",
            "¿Desea eliminar este medicamento?",
            "Sí",
            "No");

        if (confirmar)
        {
            await App.Database.DeleteMedicamentoAsync(medicamento);
            await CargarMedicamentos();
        }
    }
}
