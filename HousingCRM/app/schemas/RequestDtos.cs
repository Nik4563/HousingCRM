using System.ComponentModel.DataAnnotations;
using HousingCRM.App.Models;

namespace HousingCRM.App.Schemas;

public record UpdateRequestDto(
    [Required, StringLength(150)] string Title,
    [Required, StringLength(3000)] string Description);

public record CreateRequestDto(
    [Required, StringLength(150)] string Title,
    [Required, StringLength(3000)] string Description,
    [Range(1, int.MaxValue)] int ResidentId);

public record AssignEmployeeDto([Range(1, int.MaxValue)] int EmployeeId);
public record ChangeStatusDto([Required, StringLength(30)] string Status);

public record RequestResponseDto(int Id, string Title, string Description, string Status,
    DateTime CreatedAt, int ResidentId, int ManagementCompanyId, int? EmployeeId)
{
    public static RequestResponseDto From(Request request) =>
        new(request.Id, request.Title, request.Description, request.Status,
            DateTime.SpecifyKind(request.CreatedAt, DateTimeKind.Utc),
            request.ResidentId, request.ManagementCompanyId, request.EmployeeId);
}
