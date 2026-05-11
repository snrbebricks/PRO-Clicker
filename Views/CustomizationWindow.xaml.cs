using clicker.Models;
using System.Windows;
using System.Windows.Media;

namespace clicker.Views;

public partial class CustomizationWindow : Window
{
    private readonly Character _character;

    public CustomizationWindow(Character character)
    {
        InitializeComponent();
        _character = character;
        HighlightSelected();
    }

    private void Outfit1_Click(object sender, RoutedEventArgs e) => SelectOutfit(1);
    private void Outfit2_Click(object sender, RoutedEventArgs e) => SelectOutfit(2);
    private void Outfit3_Click(object sender, RoutedEventArgs e) => SelectOutfit(3);

    private void SelectOutfit(int index)
    {
        _character.OutfitIndex = index;
        HighlightSelected();
    }

    private void HighlightSelected()
    {
        var accent = new SolidColorBrush(Color.FromRgb(34, 34, 34));
        var none = new SolidColorBrush(Colors.Transparent);

        OutfitBtn1.BorderBrush = _character.OutfitIndex == 1 ? accent : none;
        OutfitBtn2.BorderBrush = _character.OutfitIndex == 2 ? accent : none;
        OutfitBtn3.BorderBrush = _character.OutfitIndex == 3 ? accent : none;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}