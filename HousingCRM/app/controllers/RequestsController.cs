using System.ComponentModel.DataAnnotations;
using HousingCRM.App.Schemas;
using HousingCRM.App.Services;
using Microsoft.AspNetCore.Mvc;

namespace HousingCRM.App.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController(RequestService service) : ControllerBase
{
    [HttpGet]
    public Task<IEnumerable<RequestResponseDto>> List(string? status, [Range(1, int.MaxValue)] int? employeeId) =>
        service.ListAsync(status, employeeId);

    [HttpGet("{id:int}")]
    public Task<RequestResponseDto> Get(int id) => service.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<RequestResponseDto>> Create(CreateRequestDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public Task<RequestResponseDto> Update(int id, UpdateRequestDto dto) => service.UpdateAsync(id, dto);

    [HttpPatch("{id:int}/assign")]
    public Task<RequestResponseDto> Assign(int id, AssignEmployeeDto dto) => service.AssignAsync(id, dto);

    [HttpPatch("{id:int}/status")]
    public Task<RequestResponseDto> ChangeStatus(int id, ChangeStatusDto dto) => service.ChangeStatusAsync(id, dto);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
