namespace BiboLite;

public partial class RegisterPage : ContentPage
{
    private readonly AppwriteAuthService auth = new();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("Error", "Fill in all fields.", "OK");
            return;
        }

        if (password.Length < 8)
        {
            await DisplayAlertAsync("Error",
                "Password must have at least 8 characters.", "OK");
            return;
        }

        try
        {
            CreateAccountButton.IsEnabled = false;
            await auth.RegisterAsync(name, email, password);

            await DisplayAlertAsync("BIBO LITE",
                "Account created successfully!", "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Registration failed", ex.Message, "OK");
        }
        finally
        {
            CreateAccountButton.IsEnabled = true;
        }
    }
}
