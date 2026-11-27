namespace AcxiomCRM.ViewModels;public record UserRow(string Id,string Email,string Name,bool Active,string Role,string? ManagerId,DateTimeOffset? LockoutEnd);
