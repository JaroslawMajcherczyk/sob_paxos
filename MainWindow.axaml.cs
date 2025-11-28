using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Paxos.Monitor.ViewModels;
using Paxos.Shared;

namespace Paxos.Monitor;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);

    }
    private MainWindowViewModel Vm => (MainWindowViewModel)DataContext!;

    private async void OnGetStatusClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await Vm.GetStatusAsync();
    }

    private async void OnProposeClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await Vm.ProposeAsync();
    }

    private async void OnFaultCrashClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await Vm.SetFaultAsync(FaultMode.Crash);
    }

    private async void OnFaultDelayClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await Vm.SetFaultAsync(FaultMode.Delay);
    }

    private async void OnFaultDropClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await Vm.SetFaultAsync(FaultMode.Drop);
    }

    private async void OnFaultClearClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await Vm.ClearFaultAsync();
    }

}
