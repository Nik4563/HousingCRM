using HousingCRM.App.Data;
using HousingCRM.App.Models;
using Microsoft.EntityFrameworkCore;

namespace HousingCRM.App.Repositories;

public class DirectoryRepository(AppDbContext db)
{
    public Task<Resident?> GetResidentAsync(int id) =>
        db.Residents.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id);

    public Task<Employee?> GetEmployeeAsync(int id) =>
        db.Employees.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id);

    public Task<List<ManagementCompany>> CompaniesAsync() =>
        db.ManagementCompanies.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public Task<List<Resident>> ResidentsAsync() =>
        db.Residents.AsNoTracking().OrderBy(r => r.Id).ToListAsync();

    public Task<List<Employee>> EmployeesAsync() =>
        db.Employees.AsNoTracking().OrderBy(e => e.Id).ToListAsync();
}
