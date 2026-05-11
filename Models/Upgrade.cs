using CommunityToolkit.Mvvm.ComponentModel;

namespace clicker.Models;

public partial class Upgrade : ObservableObject
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";        // название иконки Lucide

    [ObservableProperty] private double cost;
    [ObservableProperty] private int level = 0;
    public int MaxLevel { get; set; } = 5;

    // Сколько добавляет каждый уровень
    public double ValuePerLevel { get; set; } = 1;

    // Стоимость растёт с каждым уровнем
    public double NextCost => Cost * Math.Pow(1.5, Level);

    public bool CanBuy(double score) => score >= NextCost && Level < MaxLevel;
}