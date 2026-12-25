namespace BiboLite;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(
        object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert(
                "Missing information",
                "Please enter your email and password.",
                "OK");
            return;
        }

        await DisplayAlert(
            "BIBO LITE",
            "Login page is ready. Authentication service still needs to be connected.",
            "OK");
    }

    private async void OnRegisterClicked(
        object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}
