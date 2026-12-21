namespace HousingCRM.App.Schemas;

public record CompanyDto(int Id, string Name);
public record ResidentDto(int Id, string FullName, string Address, int ManagementCompanyId);
public record EmployeeDto(int Id, string FullName, string Position, int ManagementCompanyId);
