using EmployeeDirectory.Domain.models;
using EmployeeDirectory.Infrastructure.repositories;

namespace EmployeeDirectory.Application.services;

public interface IEmployeeService
{
    Task<IEnumerable<Employee>> GetEmployeesAsync();
    Task<Employee?> GetEmployeeAsync(int id);
    Task<int> CreateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int id);
    
}

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public Task<IEnumerable<Employee>> GetEmployeesAsync()
    {
        return _employeeRepository.GetAllEmployeesAsync();
    }

    public Task<Employee?> GetEmployeeAsync(int id)
    {
        return _employeeRepository.GetEmployeeAsync(id);
    }

    public Task<int> CreateEmployeeAsync(Employee employee)
    {
        return _employeeRepository.CreateEmployeeAsync(employee);
    }

    public Task<bool> DeleteEmployeeAsync(int id)
    {
        return _employeeRepository.DeleteEmployeeAsync(id);
    }
}
