using Avalonia.Controls;
using Avalonia.Input;
using Rayo.ViewModels;

namespace Rayo.Views;

public partial class MainView : UserControl
{
    public MainView() => InitializeComponent();

    private MainViewModel? Vm => DataContext as MainViewModel;

    private void OnEmpezar(object? sender, PointerPressedEventArgs e) => Vm?.Empezar();
    private void OnTocar(object? sender, PointerPressedEventArgs e) => Vm?.Tocar();
    private void OnOtraVez(object? sender, PointerPressedEventArgs e) => Vm?.OtraVez();
}