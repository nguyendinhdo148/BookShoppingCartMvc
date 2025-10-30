using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

public class RoleManagementViewModel
{
    public IEnumerable<ApplicationUser> Users { get; set; }
    public IEnumerable<IdentityRole> Roles { get; set; }
    public Dictionary<string, List<string>> UserRoles { get; set; } = new Dictionary<string, List<string>>();
}
