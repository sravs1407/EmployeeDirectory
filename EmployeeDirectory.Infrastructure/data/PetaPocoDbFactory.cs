using Microsoft.Extensions.Configuration;
using PetaPoco;

namespace EmployeeDirectory.Infrastructure.data;


public interface IPetaPocoDbFactory
{
    IDatabase GetDatabase();
}
public class PetaPocoDbFactory : IPetaPocoDbFactory
{
    private readonly IConfiguration _configuration;
    
    public PetaPocoDbFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public IDatabase GetDatabase()
    {
        return new Database(_configuration.GetConnectionString("DefaultConnection"),"Microsoft.Data.SqlClient");
    }
}
