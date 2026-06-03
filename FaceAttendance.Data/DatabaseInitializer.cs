using System.Data.SQLite;

namespace FaceAttendance.Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Initialize()
    {
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();

        const string createEmployees = """
            CREATE TABLE IF NOT EXISTS Employees (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Department TEXT NOT NULL,
                FaceEncoding BLOB,
                FaceImage BLOB,
                CreatedAt TEXT NOT NULL
            )
            """;

        const string createAttendance = """
            CREATE TABLE IF NOT EXISTS AttendanceRecords (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                EmployeeId INTEGER NOT NULL,
                EmployeeName TEXT NOT NULL,
                Type TEXT NOT NULL,
                Timestamp TEXT NOT NULL,
                FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
            )
            """;

        using var cmd = connection.CreateCommand();
        cmd.CommandText = createEmployees;
        cmd.ExecuteNonQuery();

        cmd.CommandText = createAttendance;
        cmd.ExecuteNonQuery();
    }
}
