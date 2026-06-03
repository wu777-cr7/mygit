using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FaceAttendance.Data.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace FaceAttendance.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private int _todayCount;

    [ObservableProperty]
    private ObservableCollection<AttendanceRecord> _todayRecords = [];

    [ObservableProperty]
    private int _totalEmployees;

    [ObservableProperty]
    private ObservableCollection<Employee> _employees = [];

    public DashboardViewModel()
    {
        LoadData();
    }

    [RelayCommand]
    private void LoadData()
    {
        var (count, records) = AppServices.AttendanceSvc.GetTodayStats();
        TodayCount = count;
        TodayRecords = new ObservableCollection<AttendanceRecord>(records);

        var all = AppServices.EmployeeRepo.GetAll();
        TotalEmployees = all.Count;
        Employees = new ObservableCollection<Employee>(all);
    }

    [RelayCommand]
    private void DeleteEmployee(Employee? employee)
    {
        if (employee == null) return;

        var result = MessageBox.Show(
            $"确定要删除员工 \"{employee.Name}\" 吗？\n\n该员工的人脸数据和所有考勤记录将被清除。",
            "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        AppServices.AttendanceRepo.DeleteByEmployeeId(employee.Id);
        AppServices.EmployeeRepo.Delete(employee.Id);
        AppServices.RefreshFaceRecognition();
        LoadData();
    }
}
