
namespace BiboLite;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnCreateAccountClicked(
        object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert(
                "Error",
                "Please fill in all fields.",
                "OK");
            return;
        }

        await DisplayAlert(
            "BIBO LITE",
            "Registration screen is ready. Account storage still needs to be connected.",
            "OK");
    }
}
