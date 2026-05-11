using clicker.Models;
using clicker.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace clicker.ViewModels;

public partial class ShopViewModel : ObservableObject
{
    private readonly Player _player;
    private readonly BoosterService _boosterService;

    public ObservableCollection<Upgrade> Upgrades { get; } = new();
    public ObservableCollection<Booster> Boosters { get; } = new();

    public ShopViewModel(Player player, BoosterService boosterService)
    {
        _player = player;
        _boosterService = boosterService;
        InitUpgrades();
        InitBoosters();
    }

    private void InitUpgrades()
    {
        Upgrades.Add(new Upgrade
        {
            Name = "Сильный клик",
            Description = "+1 к клику за уровень",
            Icon = "MousePointerClick",
            Cost = 10,
            MaxLevel = 5,
            ValuePerLevel = 1
        });
        Upgrades.Add(new Upgrade
        {
            Name = "Пассивный доход",
            Description = "+1 очко/сек за уровень",
            Icon = "TrendingUp",
            Cost = 25,
            MaxLevel = 5,
            ValuePerLevel = 1
        });
        Upgrades.Add(new Upgrade
        {
            Name = "Авто-кликер",
            Description = "+2 клика/сек автоматически",
            Icon = "Zap",
            Cost = 100,
            MaxLevel = 3,
            ValuePerLevel = 2
        });
    }

    private void InitBoosters()
    {
        Boosters.Add(new Booster
        {
            Name = "x2 клик",
            Icon = "Flame",
            Multiplier = 2.0,
            Cost = 50,
            DurationSeconds = 30
        });
        Boosters.Add(new Booster
        {
            Name = "x3 всё",
            Icon = "Rocket",
            Multiplier = 3.0,
            Cost = 150,
            DurationSeconds = 20
        });
    }

    [RelayCommand]
    private void BuyUpgrade(Upgrade upgrade)
    {
        if (!upgrade.CanBuy(_player.Score)) return;

        _player.Score -= upgrade.NextCost;
        upgrade.Level++;

        // Применяем эффект
        if (upgrade.Name == "Сильный клик")
            _player.ClickValue += upgrade.ValuePerLevel;
        else if (upgrade.Name == "Пассивный доход")
            _player.PassiveIncome += upgrade.ValuePerLevel;
        // Авто-кликер обрабатывается в MainViewModel
    }

    [RelayCommand]
    private void BuyBooster(Booster booster)
    {
        if (_player.Score < booster.Cost || booster.IsActive) return;
        _player.Score -= booster.Cost;
        _boosterService.Activate(booster);
    }
    public Player Player { get; set; } = null!;
}