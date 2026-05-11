using clicker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Threading;

namespace clicker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public Player Player { get; } = new();
        public Character Character { get; } = new();

        private readonly DispatcherTimer _timer;

        public MainViewModel()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += (_, _) => Player.Score += Player.PassiveIncome;
            _timer.Start();
        }

        [RelayCommand]
        private void Click() => Player.Score += Player.ClickValue;
    }
}
