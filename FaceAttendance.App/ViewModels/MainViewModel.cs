using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FaceAttendance.App.Views;
using System.Windows.Controls;

namespace FaceAttendance.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private UserControl? _currentView;

    [ObservableProperty]
    private bool _isDashboardSelected = true;

    [ObservableProperty]
    private bool _isRegisterSelected;

    [ObservableProperty]
    private bool _isCheckInSelected;

    [ObservableProperty]
    private bool _isRecordsSelected;

    public MainViewModel()
    {
        NavigateDashboard();
    }

    [RelayCommand]
    private void NavigateDashboard()
    {
        CurrentView = new DashboardView();
        SetSelected("Dashboard");
    }

    [RelayCommand]
    private void NavigateRegister()
    {
        CurrentView = new RegisterView();
        SetSelected("Register");
    }

    [RelayCommand]
    private void NavigateCheckIn()
    {
        CurrentView = new CheckInView();
        SetSelected("CheckIn");
    }

    [RelayCommand]
    private void NavigateRecords()
    {
        CurrentView = new RecordsView();
        SetSelected("Records");
    }

    private void SetSelected(string name)
    {
        IsDashboardSelected = name == "Dashboard";
        IsRegisterSelected = name == "Register";
        IsCheckInSelected = name == "CheckIn";
        IsRecordsSelected = name == "Records";
    }
}
