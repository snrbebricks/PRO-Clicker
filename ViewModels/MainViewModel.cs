using clicker.Models;
using clicker.Services;
using clicker.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Threading;

namespace clicker.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public Player Player { get; } = new();
    public Character Character { get; } = new();
    public BoosterService BoosterService { get; }
    public ShopViewModel ShopViewModel { get; }

    private readonly DispatcherTimer _passiveTimer;
    private readonly DispatcherTimer _autoClickTimer;

    public MainViewModel()
    {
        BoosterService = new BoosterService(Player);
        ShopViewModel = new ShopViewModel(Player, BoosterService);

        // Пассивный доход
        _passiveTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _passiveTimer.Tick += (_, _) =>
            Player.Score += Player.PassiveIncome * Player.BoosterMultiplier;
        _passiveTimer.Start();

        // Авто-кликер
        _autoClickTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _autoClickTimer.Tick += (_, _) =>
        {
            var autoLevel = ShopViewModel.Upgrades
                .FirstOrDefault(u => u.Name == "Авто-кликер");
            if (autoLevel is { Level: > 0 })
                Player.Score += autoLevel.ValuePerLevel
                                * autoLevel.Level
                                * Player.BoosterMultiplier;
        };
        _autoClickTimer.Start();
    }

    [RelayCommand]
    private void Click() =>
        Player.Score += Player.ClickValue * Player.BoosterMultiplier;

    [RelayCommand]
    private void Reset()
    {
        Player.Score = 0;
        Player.ClickValue = 1;
        Player.PassiveIncome = 0;
        Player.BoosterMultiplier = 1;
        Character.OutfitIndex = 1;
        foreach (var u in ShopViewModel.Upgrades) u.Level = 0;
    }
}