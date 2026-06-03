using System.Data.SQLite;
using FaceAttendance.Data.Models;

namespace FaceAttendance.Data;

public class EmployeeRepository
{
    private readonly string _connectionString;

    public EmployeeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Add(Employee employee)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        const string sql = "INSERT INTO Employees (Name, Department, FaceEncoding, FaceImage, CreatedAt) VALUES (@Name, @Dept, @Encoding, @Image, @CreatedAt)";
        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", employee.Name);
        cmd.Parameters.AddWithValue("@Dept", employee.Department);
        cmd.Parameters.AddWithValue("@Encoding", (object?)employee.FaceEncoding ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Image", (object?)employee.FaceImage ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CreatedAt", employee.CreatedAt);
        cmd.ExecuteNonQuery();
    }

    public List<Employee> GetAll()
    {
        var list = new List<Employee>();
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand("SELECT * FROM Employees", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Employee
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Department = reader.GetString(2),
                FaceEncoding = reader.IsDBNull(3) ? null : (byte[])reader["FaceEncoding"],
                FaceImage = reader.IsDBNull(4) ? null : (byte[])reader["FaceImage"],
                CreatedAt = reader.GetString(5)
            });
        }
        return list;
    }

    public Employee? GetById(int id)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand("SELECT * FROM Employees WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Employee
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Department = reader.GetString(2),
                FaceEncoding = reader.IsDBNull(3) ? null : (byte[])reader["FaceEncoding"],
                FaceImage = reader.IsDBNull(4) ? null : (byte[])reader["FaceImage"],
                CreatedAt = reader.GetString(5)
            };
        }
        return null;
    }

    public void Delete(int id)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = new SQLiteCommand("DELETE FROM Employees WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
}
