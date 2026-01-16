namespace EntityFrameworkCodeFirstDesign.Data.Entities;

public class Employee
{
    public int Id { get; set; }
    public required string EmpName { get; set; }
    public required decimal Salary { get; set; }
    public int DeptId { get; set; }
}
