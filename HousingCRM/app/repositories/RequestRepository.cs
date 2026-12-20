using HousingCRM.App.Data;
using HousingCRM.App.Models;
using Microsoft.EntityFrameworkCore;

namespace HousingCRM.App.Repositories;

public class RequestRepository(AppDbContext db)
{
    public Task<List<Request>> GetAllAsync(string? status, int? employeeId)
    {
        var query = db.Requests.AsNoTracking();
        if (status != null) query = query.Where(r => r.Status == status);
        if (employeeId != null) query = query.Where(r => r.EmployeeId == employeeId);
        return query.OrderByDescending(r => r.Id).ToListAsync();
    }

    public Task<Request?> GetByIdAsync(int id) =>
        db.Requests.SingleOrDefaultAsync(r => r.Id == id);

    public void Add(Request request) => db.Requests.Add(request);
    public void Delete(Request request) => db.Requests.Remove(request);
    public Task SaveAsync() => db.SaveChangesAsync();
}
