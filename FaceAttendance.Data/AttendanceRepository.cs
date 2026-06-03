using System.Data.SQLite;
using FaceAttendance.Data.Models;

namespace FaceAttendance.Data;

public class AttendanceRepository
{
    private readonly string _connectionString;

    public AttendanceRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Add(AttendanceRecord record)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        const string sql = "INSERT INTO AttendanceRecords (EmployeeId, EmployeeName, Type, Timestamp) VALUES (@EmpId, @Name, @Type, @Timestamp)";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@EmpId", record.EmployeeId);
        cmd.Parameters.AddWithValue("@Name", record.EmployeeName);
        cmd.Parameters.AddWithValue("@Type", record.Type);
        cmd.Parameters.AddWithValue("@Timestamp", record.Timestamp);
        cmd.ExecuteNonQuery();
    }

    public List<AttendanceRecord> GetByDate(string date)
    {
        var list = new List<AttendanceRecord>();
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(
            "SELECT * FROM AttendanceRecords WHERE Timestamp LIKE @Date ORDER BY Timestamp DESC", conn);
        cmd.Parameters.AddWithValue("@Date", date + "%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(ReadRecord(reader));
        }
        return list;
    }

    public List<AttendanceRecord> GetAll()
    {
        var list = new List<AttendanceRecord>();
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand("SELECT * FROM AttendanceRecords ORDER BY Timestamp DESC", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(ReadRecord(reader));
        }
        return list;
    }

    public List<AttendanceRecord> Search(string? name, string? date)
    {
        var list = new List<AttendanceRecord>();
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        var conditions = new List<string>();
        if (!string.IsNullOrWhiteSpace(name))
            conditions.Add("EmployeeName LIKE @Name");
        if (!string.IsNullOrWhiteSpace(date))
            conditions.Add("Timestamp LIKE @Date");

        var where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
        using var cmd = new SQLiteCommand($"SELECT * FROM AttendanceRecords {where} ORDER BY Timestamp DESC", conn);
        if (!string.IsNullOrWhiteSpace(name))
            cmd.Parameters.AddWithValue("@Name", $"%{name}%");
        if (!string.IsNullOrWhiteSpace(date))
            cmd.Parameters.AddWithValue("@Date", date + "%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(ReadRecord(reader));
        }
        return list;
    }

    public AttendanceRecord? GetLatestByEmployee(int employeeId)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(
            "SELECT * FROM AttendanceRecords WHERE EmployeeId = @Id ORDER BY Timestamp DESC LIMIT 1", conn);
        cmd.Parameters.AddWithValue("@Id", employeeId);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return ReadRecord(reader);
        return null;
    }

    public int GetTodayCount(string date)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand(
            "SELECT COUNT(DISTINCT EmployeeId) FROM AttendanceRecords WHERE Timestamp LIKE @Date", conn);
        cmd.Parameters.AddWithValue("@Date", date + "%");
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void DeleteByEmployeeId(int employeeId)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand("DELETE FROM AttendanceRecords WHERE EmployeeId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", employeeId);
        cmd.ExecuteNonQuery();
    }

    private static AttendanceRecord ReadRecord(SQLiteDataReader reader)
    {
        return new AttendanceRecord
        {
            Id = reader.GetInt32(0),
            EmployeeId = reader.GetInt32(1),
            EmployeeName = reader.GetString(2),
            Type = reader.GetString(3),
            Timestamp = reader.GetString(4)
        };
    }
}
