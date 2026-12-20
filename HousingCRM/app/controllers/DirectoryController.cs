using HousingCRM.App.Schemas;
using HousingCRM.App.Services;
using Microsoft.AspNetCore.Mvc;

namespace HousingCRM.App.Controllers;

[ApiController]
[Route("api")]
public class DirectoryController(DirectoryService service) : ControllerBase
{
    [HttpGet("companies")]
    public Task<IEnumerable<CompanyDto>> Companies() => service.CompaniesAsync();

    [HttpGet("employees")]
    public Task<IEnumerable<EmployeeDto>> Employees() => service.EmployeesAsync();

    [HttpGet("residents")]
    public Task<IEnumerable<ResidentDto>> Residents() => service.ResidentsAsync();
}
