using EmployeeDirectory.Domain.models;
using EmployeeDirectory.Infrastructure.data;
using PetaPoco;

namespace EmployeeDirectory.Infrastructure.repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeAsync(int id);
    Task<int> CreateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int id);
}
public class EmployeeRepository : IEmployeeRepository
{
    private  readonly IPetaPocoDbFactory _dbFactory;

    public EmployeeRepository(IPetaPocoDbFactory dbFactory)
    {
        _dbFactory=dbFactory;
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        return GetDatabase().Fetch<Employee>("SELECT * FROM Employee");
    }

    public async Task<Employee?> GetEmployeeAsync(int id)
    {
        return GetDatabase().SingleOrDefault<Employee>("SELECT * FROM Employee WHERE Id = @Id", new { Id = id });
    }

    public async Task<int> CreateEmployeeAsync(Employee employee)
    {
        return (int)GetDatabase().Insert(employee);
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        var rows = GetDatabase().Delete<Employee>(id);
        return rows > 0;
    }
    
    private IDatabase GetDatabase()
    {
        return _dbFactory.GetDatabase();
    }
}