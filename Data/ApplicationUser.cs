using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Qck.Task.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [StringLength(255), Display(Name = "Name")]
    public string? FullName { get; set; }
    public UserType UserType { get; set; }
}

public enum UserType
{
    Superuser,
    Manager,
    Accounts,
    Operations,
    Worker,
    Customer
}