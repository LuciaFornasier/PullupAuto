using CommunityToolkit.Mvvm.ComponentModel;

namespace PullupAuto.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}