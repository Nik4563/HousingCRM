using HousingCRM.App.Models;
using Microsoft.EntityFrameworkCore;

namespace HousingCRM.App.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();
        if (await db.ManagementCompanies.AnyAsync()) return;

        db.ManagementCompanies.AddRange(
            new() { Id = 1, Name = "УК Комфорт", MaxBotId = "demo-comfort" },
            new() { Id = 2, Name = "УК Уют", MaxBotId = "demo-uyut" });
        db.Residents.AddRange(
            new() { Id = 1, FullName = "Иван Иванов", Address = "ул. Ленина, 10, кв. 5", ManagementCompanyId = 1, MaxUserId = "demo-1" },
            new() { Id = 2, FullName = "Анна Петрова", Address = "ул. Мира, 2, кв. 8", ManagementCompanyId = 2, MaxUserId = "demo-2" });
        db.Employees.AddRange(
            new() { Id = 1, FullName = "Олег Смирнов", Position = "Электрик", ManagementCompanyId = 1 },
            new() { Id = 2, FullName = "Илья Орлов", Position = "Сантехник", ManagementCompanyId = 1 },
            new() { Id = 3, FullName = "Павел Соколов", Position = "Сантехник", ManagementCompanyId = 2 });
        db.Requests.AddRange(
            new() { Title = "Не горит свет", Description = "На втором этаже погасла лампа", ResidentId = 1, ManagementCompanyId = 1 },
            new() { Title = "Течёт кран", Description = "Подтекает кран в подвале", ResidentId = 2, ManagementCompanyId = 2 });
        await db.SaveChangesAsync();
    }
}
