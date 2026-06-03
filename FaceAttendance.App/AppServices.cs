using System.IO;
using FaceAttendance.Core.Services;
using FaceAttendance.Data;

namespace FaceAttendance.App;

public static class AppServices
{
    public static string DbPath { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "attendance.db");
    public static string ConnectionString => $"Data Source={DbPath};Version=3;";
    public static DatabaseInitializer DbInit { get; }
    public static EmployeeRepository EmployeeRepo { get; }
    public static AttendanceRepository AttendanceRepo { get; }
    public static AttendanceService AttendanceSvc { get; }
    public static FaceRecognitionService FaceRecognition { get; }
    public static CameraService Camera { get; }

    static AppServices()
    {
        DbInit = new DatabaseInitializer(ConnectionString);
        DbInit.Initialize();

        EmployeeRepo = new EmployeeRepository(ConnectionString);
        AttendanceRepo = new AttendanceRepository(ConnectionString);
        AttendanceSvc = new AttendanceService(EmployeeRepo, AttendanceRepo);
        FaceRecognition = new FaceRecognitionService();
        Camera = new CameraService();

        RefreshFaceRecognition();
    }

    public static void RefreshFaceRecognition()
    {
        var employees = EmployeeRepo.GetAll().Where(e => e.FaceEncoding != null).ToList();
        if (employees.Count > 0)
            FaceRecognition.Train(employees);
    }
}
