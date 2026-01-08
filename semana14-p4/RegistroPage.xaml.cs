using semana14_p4.Models;

namespace semana14_p4;

public partial class RegistroPage : ContentPage
{
    private Medicamento? medicamento;

    public RegistroPage(Medicamento? medicamento = null)
    {
        InitializeComponent();

        if (medicamento != null)
        {
            this.medicamento = medicamento;

            NombreEntry.Text = medicamento.Nombre;
            PrecioEntry.Text = medicamento.Precio.ToString();
            StockEntry.Text = medicamento.Stock.ToString();

            btnGuardar.Text = "Actualizar";
        }
    }


    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        var medicamento = new Medicamento
        {
            Nombre = NombreEntry.Text,
            Precio = double.Parse(PrecioEntry.Text),
            Stock = int.Parse(StockEntry.Text)
        };

        await App.Database.SaveMedicamentoAsync(medicamento);
        await DisplayAlert("Éxito", "Medicamento guardado", "OK");
    }

}

