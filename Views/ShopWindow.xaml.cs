using clicker.ViewModels;
using System.Windows;

namespace clicker.Views;

public partial class ShopWindow : Window
{
    public ShopWindow(ShopViewModel vm, Models.Player player)
    {
        InitializeComponent();
        DataContext = vm;
        // передаём player для отображения баланса в шапке
        vm.Player = player;
    }
}