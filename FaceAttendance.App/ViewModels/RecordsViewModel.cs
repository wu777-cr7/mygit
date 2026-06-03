using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FaceAttendance.Data.Models;
using System.Collections.ObjectModel;
using System.IO;

namespace FaceAttendance.App.ViewModels;

public partial class RecordsViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<AttendanceRecord> _records = [];

    [ObservableProperty]
    private string _searchName = string.Empty;

    [ObservableProperty]
    private string _searchDate = DateTime.Now.ToString("yyyy-MM-dd");

    [ObservableProperty]
    private int _totalCount;

    public RecordsViewModel()
    {
        LoadAll();
    }

    [RelayCommand]
    private void LoadAll()
    {
        var all = AppServices.AttendanceRepo.GetAll();
        Records = new ObservableCollection<AttendanceRecord>(all);
        TotalCount = all.Count;
    }

    [RelayCommand]
    private void Search()
    {
        var results = AppServices.AttendanceRepo.Search(
            string.IsNullOrWhiteSpace(SearchName) ? null : SearchName.Trim(),
            string.IsNullOrWhiteSpace(SearchDate) ? null : SearchDate.Trim());
        Records = new ObservableCollection<AttendanceRecord>(results);
        TotalCount = results.Count;
    }

    [RelayCommand]
    private void ExportCsv()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV文件 (*.csv)|*.csv",
            FileName = $"考勤记录_{DateTime.Now:yyyyMMdd}.csv"
        };

        if (dialog.ShowDialog() == true)
        {
            var lines = new List<string> { "ID,员工姓名,类型,时间" };
            foreach (var r in Records)
            {
                lines.Add($"{r.Id},{r.EmployeeName},{r.TypeDisplay},{r.Timestamp}");
            }
            File.WriteAllLines(dialog.FileName, lines, System.Text.Encoding.UTF8);
        }
    }
}
