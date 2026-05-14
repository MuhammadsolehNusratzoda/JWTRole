namespace JwtRoleAuthApi.Models;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string User = "User";
    public static readonly IReadOnlyList<string> All = new[] { Admin, Manager, User };
}
