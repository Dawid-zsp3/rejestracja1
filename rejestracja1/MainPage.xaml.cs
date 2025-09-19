namespace rejestracja1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

    }
    private void OnLoginClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim();
        string password = PasswordEntry.Text;

        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            MessageLabel.Text = "Nieprawidłowy e-mail";
            MessageLabel.TextColor = Colors.Red;
            return;
        }
        if (password != "123456789")
        {
            MessageLabel.Text = "Hasła się różnią";
            MessageLabel.TextColor = Colors.Red;
            return;
        }
        MessageLabel.Text = "$witaj {email}";
        MessageLabel.TextColor = Colors.Green;
        return;
    }
}