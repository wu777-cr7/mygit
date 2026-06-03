namespace FaceAttendance.Data.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public byte[]? FaceEncoding { get; set; }
    public byte[]? FaceImage { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}
