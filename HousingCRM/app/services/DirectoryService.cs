using HousingCRM.App.Repositories;
using HousingCRM.App.Schemas;

namespace HousingCRM.App.Services;

public class DirectoryService(DirectoryRepository directory)
{
    public async Task<IEnumerable<CompanyDto>> CompaniesAsync() =>
        (await directory.CompaniesAsync()).Select(c => new CompanyDto(c.Id, c.Name));

    public async Task<IEnumerable<ResidentDto>> ResidentsAsync() =>
        (await directory.ResidentsAsync()).Select(r =>
            new ResidentDto(r.Id, r.FullName, r.Address, r.ManagementCompanyId));

    public async Task<IEnumerable<EmployeeDto>> EmployeesAsync() =>
        (await directory.EmployeesAsync()).Select(e =>
            new EmployeeDto(e.Id, e.FullName, e.Position, e.ManagementCompanyId));
}
