using AutoMapper;
using EmployeeDirectory.Application.DTOs;
using EmployeeDirectory.Domain.models;

namespace EmployeeDirectory.Application.mapper;

public class EmployeeMapper : Profile
{
    public EmployeeMapper()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();  
    }
}