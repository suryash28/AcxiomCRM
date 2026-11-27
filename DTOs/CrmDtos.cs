using System.ComponentModel.DataAnnotations;
namespace AcxiomCRM.DTOs;
public record CustomerDto([Required,StringLength(30)]string CustomerCode,[Required,StringLength(100)]string CustomerName,[Required,EmailAddress,StringLength(150)]string Email,[Required,RegularExpression(@"^[0-9]{10}$")]string Phone,string? CompanyName,string? Address,string? City,string? State,string? AssignedTo);
public record LeadDto([Required]string LeadCode,[Required,StringLength(100)]string LeadName,[EmailAddress]string? Email,[RegularExpression(@"^[0-9]{10}$")]string? Phone,string? CompanyName,string? Source,[Range(0,1000000000)]decimal ExpectedValue,string? AssignedTo);
public record OpportunityDto([Required]string OpportunityName,[Range(1,int.MaxValue)]int CustomerId,int? LeadId,[Range(typeof(decimal),"0.01","1000000000")]decimal Amount,[Range(0,100)]int Probability,DateTime ExpectedCloseDate,string? AssignedTo);
