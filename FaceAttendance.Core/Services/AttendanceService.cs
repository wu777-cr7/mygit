using FaceAttendance.Data.Models;
using FaceAttendance.Data;

namespace FaceAttendance.Core.Services;

public class AttendanceService
{
    private readonly EmployeeRepository _employeeRepo;
    private readonly AttendanceRepository _attendanceRepo;

    public AttendanceService(EmployeeRepository employeeRepo, AttendanceRepository attendanceRepo)
    {
        _employeeRepo = employeeRepo;
        _attendanceRepo = attendanceRepo;
    }

    public void Record(int employeeId)
    {
        var emp = _employeeRepo.GetById(employeeId);
        if (emp == null) return;

        var now = DateTime.Now;
        var timestamp = now.ToString("yyyy-MM-dd HH:mm:ss");

        var last = _attendanceRepo.GetLatestByEmployee(employeeId);
        if (last != null)
        {
            var lastTime = DateTime.Parse(last.Timestamp);
            if ((now - lastTime).TotalMinutes < 5) return;
        }

        var type = DetermineType(last);

        var record = new AttendanceRecord
        {
            EmployeeId = employeeId,
            EmployeeName = emp.Name,
            Type = type,
            Timestamp = timestamp
        };

        _attendanceRepo.Add(record);
    }

    private static string DetermineType(AttendanceRecord? last)
    {
        if (last == null) return "CheckIn";
        return last.Type == "CheckIn" ? "CheckOut" : "CheckIn";
    }

    public (int todayCount, List<AttendanceRecord> todayRecords) GetTodayStats()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var count = _attendanceRepo.GetTodayCount(today);
        var records = _attendanceRepo.GetByDate(today);
        return (count, records);
    }
}
