using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoMAUI.Views;
using ProyectoMAUI.Views.Home;

namespace ProyectoMAUI.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private View currentView;

    public DashboardViewModel()
    {
        CurrentView = new HomeView();
    }

    [RelayCommand]
    private void ShowHome()
    {
        CurrentView = new HomeView();
    }
}
