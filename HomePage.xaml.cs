namespace BiboLite;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnPostClicked(object sender, EventArgs e)
    {
        string post = PostEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(post))
        {
            await DisplayAlertAsync("BIBO LITE",
                "Write something first.", "OK");
            return;
        }

        var postCard = new Frame
        {
            BackgroundColor = Colors.White,
            Padding = 15,
            CornerRadius = 12,
            Content = new Label
            {
                Text = post,
                TextColor = Colors.Black,
                FontSize = 16
            }
        };

        FeedLayout.Children.Insert(0, postCard);
        PostEntry.Text = "";
    }
}
