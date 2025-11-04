using System.Windows.Input;
using Microsoft.Maui.Graphics;
using MauiLAB2.ViewModels;

namespace MauiLAB2.ViewModels.Pages
{
    public class MainPageViewModel : BaseViewModel
    {
        private bool _isLiked;
        private bool _isAdoptionRequested;

        public ICommand LikeCommand { get; }
        public ICommand AdoptionCommand { get; }

        public MainPageViewModel()
        {
            LikeCommand = new RelayCommand(ToggleLike);
            AdoptionCommand = new RelayCommand(async () => await ToggleAdoptionAsync());
            UpdateLikeText();
            UpdateAdoptionButton();
        }

        public bool IsLiked
        {
            get => _isLiked;
            set
            {
                if (SetProperty(ref _isLiked, value))
                    UpdateLikeText();
            }
        }

        public bool IsAdoptionRequested
        {
            get => _isAdoptionRequested;
            set
            {
                if (SetProperty(ref _isAdoptionRequested, value))
                    UpdateAdoptionButton();
            }
        }

        private string _likeButtonText = "♡ Like";
        public string LikeButtonText
        {
            get => _likeButtonText;
            private set
            {
                SetProperty(ref _likeButtonText, value);
            }
        }

        private string _adoptionButtonText = "Adoption";
        public string AdoptionButtonText
        {
            get => _adoptionButtonText;
            private set
            {
                SetProperty(ref _adoptionButtonText, value);
            }
        }

        private Color _adoptionButtonColor = Color.FromArgb("#4CAF50");
        public Color AdoptionButtonColor
        {
            get => _adoptionButtonColor;
            private set
            {
                SetProperty(ref _adoptionButtonColor, value);
            }
        }

        private void ToggleLike()
        {
            IsLiked = !IsLiked;
        }

        private void UpdateLikeText()
        {
            LikeButtonText = IsLiked ? "♥ Liked" : "♡ Like";
        }

        private async Task ToggleAdoptionAsync()
        {
            if (!IsAdoptionRequested)
            {
                var answer = await Shell.Current.DisplayAlert(
                    "Adopt JuneJune",
                    "Would you like to proceed with adopting this lovely beagle?",
                    "Yes, Adopt!",
                    "Cancel");

                if (answer)
                {
                    await Shell.Current.DisplayAlert(
                        "Adoption Request Sent",
                        "Thank you for your interest in adopting JuneJune! Our team will contact you within 24 hours to arrange a meeting.",
                        "OK");
                    IsAdoptionRequested = true;
                }
            }
            else
            {
                var cancel = await Shell.Current.DisplayAlert(
                    "Cancel Adoption Request",
                    "Are you sure you want to cancel your adoption request for JuneJune?",
                    "Yes, Cancel",
                    "Keep Request");

                if (cancel)
                {
                    IsAdoptionRequested = false;
                }
            }
        }

        private void UpdateAdoptionButton()
        {
            if (IsAdoptionRequested)
            {
                AdoptionButtonText = "Cancel Request";
                AdoptionButtonColor = Color.FromArgb("#FF6B6B");
            }
            else
            {
                AdoptionButtonText = "Adoption";
                AdoptionButtonColor = Color.FromArgb("#4CAF50");
            }
        }

    }
}