namespace MauiLAB2
{
    public partial class MainPage : ContentPage
    {
        private bool isLiked = false;
        private bool isAdoptionRequested = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnAdoptionClicked(object sender, System.EventArgs e)
        {
            var button = (Button)sender;

            if (!isAdoptionRequested)
            {
                // Button press animation
                await button.ScaleTo(0.95, 100);
                await button.ScaleTo(1.0, 100);

                bool answer = await DisplayAlert("Adopt JuneJune",
                    "Would you like to proceed with adopting this lovely beagle?",
                    "Yes, Adopt!", "Cancel");

                if (answer)
                {
                    await DisplayAlert("Adoption Request Sent",
                        "Thank you for your interest in adopting JuneJune! Our team will contact you within 24 hours to arrange a meeting.",
                        "OK");

                    // Update button state
                    button.Text = "Cancel Request";
                    button.BackgroundColor = Color.FromArgb("#FF6B6B");
                    isAdoptionRequested = true;
                }
            }
            else
            {
                // Cancel adoption request
                bool cancelAnswer = await DisplayAlert("Cancel Adoption Request",
                    "Are you sure you want to cancel your adoption request for JuneJune?",
                    "Yes, Cancel", "Keep Request");

                if (cancelAnswer)
                {
                    button.Text = "Adoption";
                    button.BackgroundColor = Color.FromArgb("#87CEEB");
                    isAdoptionRequested = false;

                    await DisplayAlert("Request Cancelled",
                        "Your adoption request has been cancelled.",
                        "OK");
                }
            }
        }

        private async void OnLikeClicked(object sender, System.EventArgs e)
        {
            var button = (Button)sender;

            await button.ScaleTo(0.95, 100);
            await button.ScaleTo(1.0, 100);

            if (!isLiked)
            {
                // Like
                button.Text = "❤️ Liked";
                button.BackgroundColor = Color.FromArgb("#FFE0E0");
                button.BorderColor = Color.FromArgb("#FFB6C1");
                button.TextColor = Color.FromArgb("#E74C3C");
                isLiked = true;

                await DisplayAlert("Added to Favorites",
                    "JuneJune has been added to your favorites!",
                    "OK");
            }
            else
            {
                // Unlike
                button.Text = "🤍 Like";
                button.BackgroundColor = Colors.White;
                button.BorderColor = Color.FromArgb("#DDDDDD");
                button.TextColor = Colors.Black;
                isLiked = false;

                await DisplayAlert("Removed from Favorites",
                    "JuneJune has been removed from your favorites.",
                    "OK");
            }
        }
    }
}