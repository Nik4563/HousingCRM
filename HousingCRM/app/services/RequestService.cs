using HousingCRM.App.Exceptions;
using HousingCRM.App.Models;
using HousingCRM.App.Repositories;
using HousingCRM.App.Schemas;

namespace HousingCRM.App.Services;

public class RequestService(RequestRepository requests, DirectoryRepository directory,
    ILogger<RequestService> logger)
{
    public async Task<IEnumerable<RequestResponseDto>> ListAsync(string? status, int? employeeId) =>
        (await requests.GetAllAsync(status, employeeId)).Select(RequestResponseDto.From);

    private async Task<Request> FindAsync(int id) =>
        await requests.GetByIdAsync(id) ?? throw new NotFoundException($"Заявка №{id} не найдена.");

    public async Task<RequestResponseDto> GetAsync(int id) =>
        RequestResponseDto.From(await FindAsync(id));

    public async Task<RequestResponseDto> CreateAsync(CreateRequestDto dto)
    {
        var resident = await directory.GetResidentAsync(dto.ResidentId)
            ?? throw new NotFoundException("Житель не найден.");
        var request = new Request
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            ResidentId = resident.Id,
            ManagementCompanyId = resident.ManagementCompanyId
        };
        requests.Add(request);
        return await SaveAsync(request);
    }

    public async Task<RequestResponseDto> UpdateAsync(int id, UpdateRequestDto dto)
    {
        var request = await FindAsync(id);
        if (request.Status == RequestStatus.Closed)
            throw new BusinessRuleException("Закрытую заявку нельзя редактировать.");
        request.Title = dto.Title.Trim();
        request.Description = dto.Description.Trim();
        return await SaveAsync(request);
    }

    public async Task<RequestResponseDto> AssignAsync(int id, AssignEmployeeDto dto)
    {
        var request = await FindAsync(id);
        if (request.Status != RequestStatus.New)
            throw new BusinessRuleException("Назначить исполнителя можно только для новой заявки.");
        var employee = await directory.GetEmployeeAsync(dto.EmployeeId)
            ?? throw new NotFoundException("Сотрудник не найден.");
        if (employee.ManagementCompanyId != request.ManagementCompanyId)
            throw new BusinessRuleException("Сотрудник работает в другой управляющей компании.");
        request.EmployeeId = employee.Id;
        request.Status = RequestStatus.Assigned;
        return await SaveAsync(request);
    }

    public async Task<RequestResponseDto> ChangeStatusAsync(int id, ChangeStatusDto dto)
    {
        var request = await FindAsync(id);
        if (request.EmployeeId == null)
            throw new BusinessRuleException("Сначала назначьте исполнителя.");
        if (!RequestStatus.CanTransition(request.Status, dto.Status))
            throw new BusinessRuleException($"Переход из статуса «{request.Status}» в «{dto.Status}» запрещён.");
        request.Status = dto.Status;
        return await SaveAsync(request);
    }

    public async Task DeleteAsync(int id)
    {
        requests.Delete(await FindAsync(id));
        await requests.SaveAsync();
        logger.LogInformation("Удалена заявка №{Id}", id);
    }

    private async Task<RequestResponseDto> SaveAsync(Request request)
    {
        await requests.SaveAsync();
        logger.LogInformation("Заявка №{Id} сохранена. Статус {Status}, исполнитель {EmployeeId}",
            request.Id, request.Status, request.EmployeeId);
        return RequestResponseDto.From(request);
    }
}
