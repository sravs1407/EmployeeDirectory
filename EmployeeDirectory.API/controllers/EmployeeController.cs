
using AutoMapper;
using EmployeeDirectory.Application.DTOs;
using EmployeeDirectory.Application.services;
using EmployeeDirectory.Domain.models;
using Microsoft.AspNetCore.Mvc;

namespace PetaPocoDemo.controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IMapper _mapper;

    public EmployeeController(IEmployeeService employeeService, IMapper mapper)
    {
        _employeeService = employeeService;
        _mapper = mapper;
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeService.GetEmployeesAsync();
        return Ok(employees);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetEmployeeAsync(id);

        if (employee == null)
            return NotFound($"Employee with ID {id} not found");
        var dto = _mapper.Map<EmployeeDto>(employee);
        return Ok(dto);
    }
    
    [HttpPost("add")]
    public async Task<IActionResult> Add([FromBody] Employee? employee)
    {
        if (employee == null)
            return BadRequest("Employee data is required");

        var createdEmployee = await _employeeService.CreateEmployeeAsync(employee);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEmployee },
            createdEmployee
        );
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var iSDeleted = await _employeeService.DeleteEmployeeAsync(id);

        if (!iSDeleted)
            return NotFound($"Employee with ID {id} not found");

        return Ok(iSDeleted);
    }
}