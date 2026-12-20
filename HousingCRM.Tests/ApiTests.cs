using System.Net;
using System.Net.Http.Json;
using HousingCRM.App.Data;
using HousingCRM.App.Schemas;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace HousingCRM.Tests;

public class ApiTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"housing-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;
    private const string Url = "/api/requests";
    private static readonly object Valid = new { title = "Труба", description = "Протечка", residentId = 1 };

    public ApiTests()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:HousingCRM", $"Data Source={path};Pooling=False"));
        client = factory.CreateClient();
    }

    private async Task<string> CreateAsync()
    {
        var response = await client.PostAsJsonAsync(Url, Valid);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<RequestResponseDto>();
        Assert.Equal("Новая", item!.Status);
        Assert.Equal(1, item.ManagementCompanyId);
        Assert.Null(item.EmployeeId);
        Assert.Equal($"{Url}/{item.Id}", response.Headers.Location!.AbsolutePath);
        return response.Headers.Location.AbsolutePath;
    }

    [Fact]
    public async Task Crud()
    {
        var url = await CreateAsync();
        var result = await client.PutAsJsonAsync(url, new { title = " Кран ", description = "На кухне" });
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("Кран", (await client.GetFromJsonAsync<RequestResponseDto>(url))!.Title);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Workflow()
    {
        var url = await CreateAsync();
        async Task<HttpStatusCode> Status(string status) =>
            (await client.PatchAsJsonAsync(url + "/status", new { status })).StatusCode;
        async Task<HttpStatusCode> Assign(int employeeId) =>
            (await client.PatchAsJsonAsync(url + "/assign", new { employeeId })).StatusCode;

        Assert.Equal(HttpStatusCode.Conflict, await Status("В работе"));
        Assert.Equal(HttpStatusCode.NotFound, await Assign(999));
        Assert.Equal(HttpStatusCode.Conflict, await Assign(3));
        Assert.Equal(HttpStatusCode.OK, await Assign(2));
        Assert.Equal(HttpStatusCode.Conflict, await Assign(1));
        Assert.Equal(HttpStatusCode.OK, await Status("В работе"));
        Assert.Equal(HttpStatusCode.Conflict, await Status("Закрыта"));
        var filtered = await client.GetFromJsonAsync<RequestResponseDto[]>(Url + "?status=В%20работе&employeeId=2");
        Assert.Equal(url, $"{Url}/{Assert.Single(filtered!).Id}");
        foreach (var status in new[] { "На проверке", "В работе", "На проверке", "Закрыта" })
            Assert.Equal(HttpStatusCode.OK, await Status(status));
        Assert.Equal(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(url, Valid)).StatusCode);
        Assert.Equal("Закрыта", (await client.GetFromJsonAsync<RequestResponseDto>(url))!.Status);
    }

    [Fact]
    public async Task Validation()
    {
        var empty = new { title = "  ", description = "Кран", residentId = 1 };
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Url, empty)).StatusCode);
        var missing = new { title = "Кран", description = "Кран", residentId = 999 };
        Assert.Equal(HttpStatusCode.NotFound, (await client.PostAsJsonAsync(Url, missing)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Url + "?employeeId=-1")).StatusCode);
    }

    [Fact]
    public async Task SeedDoesNotDuplicateData()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await DbInitializer.InitializeAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        Assert.Equal(2, (await client.GetFromJsonAsync<CompanyDto[]>("/api/companies"))!.Length);
        Assert.Equal(2, (await client.GetFromJsonAsync<ResidentDto[]>("/api/residents"))!.Length);
        Assert.Equal(3, (await client.GetFromJsonAsync<EmployeeDto[]>("/api/employees"))!.Length);
        Assert.Equal(2, (await client.GetFromJsonAsync<RequestResponseDto[]>(Url))!.Length);
        Assert.True(File.Exists(path));
    }

    public void Dispose()
    {
        client.Dispose();
        factory.Dispose();
        File.Delete(path);
    }
}
