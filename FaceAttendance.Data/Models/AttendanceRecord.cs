namespace FaceAttendance.Data.Models;

public class AttendanceRecord
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;

    public string TypeDisplay => Type == "CheckIn" ? "签到" : "签退";
}
