namespace BiboLite;

public partial class HomePage : ContentPage
{
    private readonly VerticalStackLayout feed = new() { Spacing = 14 };
    private readonly Color ink = Color.FromArgb("#182230");
    private readonly Color muted = Color.FromArgb("#758195");
    private readonly Color blue = Color.FromArgb("#3157D5");
    private readonly Color page = Color.FromArgb("#F3F5F9");

    public HomePage()
    {
        InitializeComponent();
        BuildHome();
    }

    private void BuildHome()
    {
        MainLayout.Children.Add(BuildHeader());
        MainLayout.Children.Add(BuildSearch());
        MainLayout.Children.Add(BuildStories());
        MainLayout.Children.Add(BuildComposer());
        MainLayout.Children.Add(new Label
        {
            Text = "Your feed",
            FontSize = 21,
            FontAttributes = FontAttributes.Bold,
            TextColor = ink,
            Margin = new Thickness(18, 20, 18, 4)
        });

        feed.Margin = new Thickness(14, 0, 14, 18);
        MainLayout.Children.Add(feed);

        AddPost("BIBO LITE", "Welcome to Bibo Lite! This is your space to share moments, ideas and updates with your community.", "Just now", "BL", 0);
        AddPost("Community Updates", "Your new social home is ready. Say hello, share something positive and connect with people.", "Today", "CU", 3);

        AddBottomNavigation();
    }

    private View BuildHeader()
    {
        var logo = new Label
        {
            Text = "bibo",
            FontSize = 30,
            FontAttributes = FontAttributes.Bold,
            TextColor = blue,
            VerticalOptions = LayoutOptions.Center
        };
        var lite = new Label
        {
            Text = "LITE",
            FontSize = 11,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#18A77A"),
            Padding = new Thickness(7, 4),
            VerticalOptions = LayoutOptions.Center
        };
        var title = new HorizontalStackLayout { Spacing = 7, Children = { logo, lite } };
        var profile = new Button
        {
            Text = "N",
            WidthRequest = 42,
            HeightRequest = 42,
            CornerRadius = 21,
            Padding = 0,
            BackgroundColor = Color.FromArgb("#E5EBFF"),
            TextColor = blue,
            FontAttributes = FontAttributes.Bold
        };
        profile.Clicked += async (_, _) => await DisplayAlertAsync("Profile", "Your profile section will be available here.", "OK");

        Grid.SetColumn(profile, 1);
        return new Grid
        {
            Padding = new Thickness(18, 12),
            BackgroundColor = Colors.White,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            Children = { title, profile }
        };
    }

    private View BuildSearch()
    {
        var search = new Entry
        {
            Placeholder = "Search Bibo Lite",
            BackgroundColor = Colors.Transparent,
            TextColor = ink,
            PlaceholderColor = muted,
            ClearButtonVisibility = ClearButtonVisibility.WhileEditing
        };
        var frame = new Border
        {
            Stroke = Color.FromArgb("#E4E8F0"),
            StrokeThickness = 1,
            BackgroundColor = Colors.White,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 14 },
            Padding = new Thickness(12, 2),
            Content = new HorizontalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    new Label { Text = "⌕", FontSize = 25, TextColor = muted, VerticalOptions = LayoutOptions.Center },
                    search
                }
            }
        };
        return new Grid { Padding = new Thickness(16, 12, 16, 4), Children = { frame } };
    }

    private View BuildStories()
    {
        var row = new HorizontalStackLayout { Spacing = 14, Padding = new Thickness(14, 10) };
        row.Children.Add(StoryBubble("＋", "Add story", true));
        row.Children.Add(StoryBubble("JM", "James", false));
        row.Children.Add(StoryBubble("AM", "Amara", false));
        row.Children.Add(StoryBubble("DK", "David", false));
        row.Children.Add(StoryBubble("SK", "Sarah", false));

        return new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            Margin = new Thickness(0, 8, 0, 0),
            Content = new ScrollView
            {
                Orientation = ScrollOrientation.Horizontal,
                Content = row
            }
        };
    }

    private View StoryBubble(string initials, string name, bool add)
    {
        var circle = new Border
        {
            WidthRequest = 58,
            HeightRequest = 58,
            Stroke = add ? blue : Color.FromArgb("#D9E2FF"),
            StrokeThickness = 2,
            BackgroundColor = add ? Color.FromArgb("#EEF2FF") : Color.FromArgb("#E8EEFF"),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 29 },
            Content = new Label
            {
                Text = initials,
                FontSize = 17,
                FontAttributes = FontAttributes.Bold,
                TextColor = blue,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            }
        };
        var item = new VerticalStackLayout
        {
            WidthRequest = 66,
            Spacing = 5,
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                circle,
                new Label { Text = name, FontSize = 11, TextColor = ink, HorizontalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.TailTruncation }
            }
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await DisplayAlertAsync(add ? "Add story" : name, add ? "Story sharing will be added soon." : "Stories will appear here.", "OK");
        item.GestureRecognizers.Add(tap);
        return item;
    }

    private View BuildComposer()
    {
        var entry = new Entry
        {
            Placeholder = "What's happening?",
            TextColor = ink,
            PlaceholderColor = muted,
            BackgroundColor = Color.FromArgb("#F5F7FB")
        };
        var postButton = new Button
        {
            Text = "Post",
            BackgroundColor = blue,
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 12,
            Padding = new Thickness(18, 8)
        };
        postButton.Clicked += (_, _) =>
        {
            var text = entry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                DisplayAlertAsync("Bibo Lite", "Write something before posting.", "OK");
                return;
            }

            AddPost("You", text, "Just now", "YO", 0);
            entry.Text = string.Empty;
        };

        var composer = new VerticalStackLayout
        {
            Padding = 14,
            Spacing = 10,
            Children =
            {
                new Label { Text = "Create a post", FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = ink },
                entry,
                new Grid
                {
                    ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
                    Children =
                    {
                        new Label { Text = "Share an update with everyone", FontSize = 12, TextColor = muted, VerticalOptions = LayoutOptions.Center },
                        postButton
                    }
                }
            }
        };

        return new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            Margin = new Thickness(0, 10, 0, 0),
            Content = composer
        };
    }

    private void AddPost(string author, string message, string time, string initials, int likes)
    {
        var name = new Label { Text = author, FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = ink };
        var timestamp = new Label { Text = time, FontSize = 11, TextColor = muted };
        var avatar = new Border
        {
            WidthRequest = 42,
            HeightRequest = 42,
            BackgroundColor = Color.FromArgb("#E8EEFF"),
            StrokeThickness = 0,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 21 },
            Content = new Label
            {
                Text = initials,
                TextColor = blue,
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            }
        };
        var authorInfo = new VerticalStackLayout { Spacing = 2, Children = { name, timestamp } };
        var header = new HorizontalStackLayout { Spacing = 10, Children = { avatar, authorInfo } };
        var body = new Label
        {
            Text = message,
            FontSize = 15,
            TextColor = ink,
            LineBreakMode = LineBreakMode.WordWrap
        };

        var likeButton = new Button
        {
            Text = $"♡  Like  ·  {likes}",
            BackgroundColor = Color.FromArgb("#F5F7FB"),
            TextColor = muted,
            CornerRadius = 10,
            FontSize = 13,
            HorizontalOptions = LayoutOptions.Fill
        };
        var commentButton = new Button
        {
            Text = "Comment",
            BackgroundColor = Color.FromArgb("#F5F7FB"),
            TextColor = muted,
            CornerRadius = 10,
            FontSize = 13,
            HorizontalOptions = LayoutOptions.Fill
        };
        var shareButton = new Button
        {
            Text = "Share",
            BackgroundColor = Color.FromArgb("#F5F7FB"),
            TextColor = muted,
            CornerRadius = 10,
            FontSize = 13,
            HorizontalOptions = LayoutOptions.Fill
        };

        var liked = false;
        likeButton.Clicked += (_, _) =>
        {
            liked = !liked;
            likes += liked ? 1 : -1;
            likeButton.Text = $"{(liked ? "♥" : "♡")}  Like  ·  {likes}";
            likeButton.TextColor = liked ? blue : muted;
        };
        commentButton.Clicked += async (_, _) => await DisplayAlertAsync("Comments", "Comments will be connected when the community feed is added.", "OK");
        shareButton.Clicked += async (_, _) => await DisplayAlertAsync("Share", "Post sharing will be available soon.", "OK");

        var actions = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 7,
            Children = { likeButton, commentButton, shareButton }
        };
        Grid.SetColumn(commentButton, 1);
        Grid.SetColumn(shareButton, 2);

        var card = new Border
        {
            BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#E8ECF3"),
            StrokeThickness = 1,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 16 },
            Padding = 14,
            Content = new VerticalStackLayout
            {
                Spacing = 13,
                Children = { header, body, actions }
            }
        };
        feed.Children.Insert(0, card);
    }

    private void AddBottomNavigation()
    {
        string[] labels = { "Home", "Friends", "Alerts", "Profile" };
        string[] symbols = { "⌂", "♧", "♡", "●" };

        for (int i = 0; i < labels.Length; i++)
        {
            int index = i;
            var button = new Button
            {
                Text = $"{symbols[i]}\n{labels[i]}",
                FontSize = 11,
                LineBreakMode = LineBreakMode.WordWrap,
                Padding = new Thickness(2, 0),
                BackgroundColor = Colors.Transparent,
                TextColor = i == 0 ? blue : muted,
                CornerRadius = 8
            };
            button.Clicked += async (_, _) =>
            {
                if (index != 0)
                    await DisplayAlertAsync(labels[index], $"{labels[index]} will be available in a future update.", "OK");
            };
            BottomNavigation.Add(button, i, 0);
        }
    }
}
