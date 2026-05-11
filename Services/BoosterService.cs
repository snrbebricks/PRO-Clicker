using clicker.Models;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace clicker.Services;

public class BoosterService
{
    public ObservableCollection<Booster> ActiveBoosters { get; } = new();

    private readonly Player _player;
    private readonly DispatcherTimer _timer;

    public BoosterService(Player player)
    {
        _player = player;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    public void Activate(Booster booster)
    {
        booster.IsActive = true;
        booster.TimeRemaining = booster.DurationSeconds;
        if (!ActiveBoosters.Contains(booster))
            ActiveBoosters.Add(booster);
        RecalculateMultiplier();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var expired = new List<Booster>();

        foreach (var b in ActiveBoosters)
        {
            b.TimeRemaining--;
            if (b.TimeRemaining <= 0)
            {
                b.IsActive = false;
                expired.Add(b);
            }
        }

        foreach (var b in expired)
            ActiveBoosters.Remove(b);

        RecalculateMultiplier();
    }

    private void RecalculateMultiplier()
    {
        double multiplier = 1.0;
        foreach (var b in ActiveBoosters)
            multiplier *= b.Multiplier;
        _player.BoosterMultiplier = multiplier;
    }
}