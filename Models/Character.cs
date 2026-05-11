using CommunityToolkit.Mvvm.ComponentModel;

namespace clicker.Models
{
    public partial class Character : ObservableObject
    {
        [ObservableProperty] private int outfitIndex = 1;
    }
}
