using clicker.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace clicker.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;
    }

    private void OpenCustomization_Click(object sender, RoutedEventArgs e)
    {
        var win = new CustomizationWindow(_vm.Character);
        win.ShowDialog();
    }

    private void ResetGame_Click(object sender, RoutedEventArgs e)
    {
        _vm.Player.Score = 0;
        _vm.Character.OutfitIndex = 1;
    }
    private void OpenShop_Click(object sender, RoutedEventArgs e)
    {
        var win = new ShopWindow(_vm.ShopViewModel, _vm.Player);
        win.Owner = this;
        win.ShowDialog();
    }
}