using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WellnessCenter.Data;
using WellnessCenter.Models;

namespace WellnessCenter.Services;

// Checks logins and creates member accounts.
public class AuthService
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AuthService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<ClaimsPrincipal?> ValidateAsync(string username, string password)
    {
        using var db = _factory.CreateDbContext();
        var name = username.Trim().ToLower();
        var user = await db.AppUsers.FirstOrDefaultAsync(u => u.Username == name);
        if (user == null) return null;
        if (_hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed) return null;

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role)
        };
        if (user.MemberId.HasValue) claims.Add(new Claim("MemberId", user.MemberId.Value.ToString()));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies"));
    }

    public async Task<Result> RegisterAsync(Member member, string username, string password)
    {
        using var db = _factory.CreateDbContext();
        var name = username.Trim().ToLower();
        if (await db.AppUsers.AnyAsync(u => u.Username == name)) return new(false, "That username is taken.");
        if (await db.Members.AnyAsync(m => m.Email == member.Email)) return new(false, "An account with that email already exists.");

        db.Members.Add(member);
        await db.SaveChangesAsync();

        var user = new AppUser { Username = name, Role = Roles.Member, MemberId = member.Id };
        user.PasswordHash = _hasher.HashPassword(user, password);
        db.AppUsers.Add(user);
        await db.SaveChangesAsync();
        return new(true, "Account created.");
    }

    public static int? GetMemberId(ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst("MemberId")?.Value, out var id) ? id : null;
}
