using System.ComponentModel.DataAnnotations;
using PetaPoco;

namespace EmployeeDirectory.Domain.models;
[TableName("Employee")]
public class Employee
{
    [Key]
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Title { get; set; }
    public int Age { get; set; }
    public int Salary { get; set; }
}