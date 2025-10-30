namespace aespinalesExamens.Views;

public partial class Registro : ContentPage

{
    string usuario;
    const double CostoUPS = 300;
    const double InicialPorcentaje = 0.15;
    const double InteresPorCuota = 0.05;
    public Registro(string user)
    {
        InitializeComponent();
        usuario = user;
        lblUsuario.Text = $"Usuario conectado: {usuario}";
        txtMontoInicial.Text = (CostoUPS * InicialPorcentaje).ToString("F2");
    }

    private void btnCalcula_Clicked(object sender, EventArgs e)
    {
        double saldo = CostoUPS - (CostoUPS * InicialPorcentaje);
        double cuota = (saldo / 3) + ( CostoUPS * InteresPorCuota);
        txtCuota.Text = cuota.ToString("F2");
    }



    private void btnResumen_Clicked(object sender, EventArgs e)
    {


        Navigation.PushAsync(new Resumen(usuario, txtNombre.Text, txtApellido.Text, pkVA.SelectedItem?.ToString(),
                , dateFecha.Date.ToShortDateString(),
                pkCiudad.SelectedItem?.ToString(), txtMontoInicial.Text, txtCuota.Text));

    }
}