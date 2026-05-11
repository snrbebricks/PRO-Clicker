using CommunityToolkit.Mvvm.ComponentModel;

namespace clicker.Models
{
    public partial class Player : ObservableObject
    {
        [ObservableProperty] private double score = 0;
        [ObservableProperty] private double clickValue = 1;
        [ObservableProperty] private double passiveIncome = 0;
        [ObservableProperty] private double boosterMultiplier = 1.0;
    }
}
