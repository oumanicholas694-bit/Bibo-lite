namespace BiboLite;

public partial class LoginPage : ContentPage
{
    private readonly AppwriteAuthService auth = new();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Enter email and password.", "OK");
            return;
        }

        try
        {
            LoginButton.IsEnabled = false;

            string? userId = await auth.LoginAsync(email, password);

            await DisplayAlert("BIBO LITE",
                "Login successful!", "OK");

            await Navigation.PushAsync(new HomePage());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Login failed", ex.Message, "OK");
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}
