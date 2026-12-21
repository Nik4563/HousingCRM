using HousingCRM.App.Models;
using Microsoft.EntityFrameworkCore;

namespace HousingCRM.App.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ManagementCompany> ManagementCompanies => Set<ManagementCompany>();
    public DbSet<Resident> Residents => Set<Resident>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Request> Requests => Set<Request>();
}
