namespace aespinalesExamens.Views;

public partial class Resumen : ContentPage
{
    public Resumen(string usuario, string nombre, string apellido, string va,
            string fecha, string ciudad, string montoInicial, string cuotaMensual)
    {
       
        InitializeComponent();
        lblUsuario.Text = $"Usuario conectado: {usuario}";
        
        lblNombre.Text = nombre;
        lblApellido.Text = apellido;
        lblVA.Text = va;
        lblFecha.Text = fecha;
        lblCiudad.Text = ciudad;
        lblMontoInicial.Text = montoInicial;
        lblCuotaMensual.Text = cuotaMensual;
        if (double.TryParse(cuotaMensual, out double cuota))
            lblTotal.Text = ((cuota * 3) + double.Parse(montoInicial)).ToString("F2");
    }



    private void btnAbrir_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Login());

    }

    private void btnCerrar_Clicked(object sender, EventArgs e)
    {
        // Pop to root (login)
        Navigation.PopToRootAsync();
    }
}