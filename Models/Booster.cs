using CommunityToolkit.Mvvm.ComponentModel;

namespace clicker.Models;

public partial class Booster : ObservableObject
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public double Multiplier { get; set; } = 2.0;
    public double Cost { get; set; } = 50;
    public int DurationSeconds { get; set; } = 30;

    [ObservableProperty] private bool isActive = false;

    private int _timeRemaining = 0;
    public int TimeRemaining
    {
        get => _timeRemaining;
        set
        {
            SetProperty(ref _timeRemaining, value);
            OnPropertyChanged(nameof(Progress)); // уведомляем Progress тоже
        }
    }

    public double Progress => DurationSeconds > 0
        ? (double)TimeRemaining / DurationSeconds
        : 0;
}