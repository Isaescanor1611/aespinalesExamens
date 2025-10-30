namespace aespinalesExamens.Views;

public partial class Login : ContentPage
{


    readonly (string user, string pass)[] credenciales =
         {
            ("estudiante2025", "moviles"),
            ("uisrael", "2025"),
            ("sistemas", "2025_1")
        };
    public Login()
    {
        InitializeComponent();
    }


    private void Iniciar_Clicked(object sender, EventArgs e)
    {
        var usuario = txtUsuario.Text;
        var password = txtClave.Text;

        bool valido = credenciales.Any(c => c.user == usuario && c.pass == password);

        if (valido)
        {
            Navigation.PushAsync(new Registro(usuario));
        }
        else
        {
            DisplayAlert("Error", "Usuario o contraseña incorrecta", "OK");
        }
    }
    
    private void btnAcerca_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Acerca (txtUsuario.Text ?? "Invitado"));
    }
}