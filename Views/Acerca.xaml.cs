namespace aespinalesExamens.Views;

public partial class Acerca : ContentPage
{
	public Acerca(string usuario)
    {
        InitializeComponent();
        lblUsuario.Text = $"Usuario conectado: {usuario}";
    }
}