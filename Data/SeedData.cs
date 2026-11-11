using Microsoft.AspNetCore.Identity;
using WellnessCenter.Models;

namespace WellnessCenter.Data;

// Creates the database and adds sample data the first time the app runs.
public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.AppUsers.Any()) return;

        var basic = new MembershipPlan { Name = "Basic", MonthlyPrice = 39.99m };
        var premium = new MembershipPlan { Name = "Premium", MonthlyPrice = 69.99m };
        var student = new MembershipPlan { Name = "Student", MonthlyPrice = 24.99m };
        db.MembershipPlans.AddRange(basic, premium, student);

        var sarah = new Instructor { FirstName = "Sarah", LastName = "Olson" };
        var mike = new Instructor { FirstName = "Mike", LastName = "Hanson" };
        db.Instructors.AddRange(sarah, mike);

        var emma = new Member { FirstName = "Emma", LastName = "Johnson", Email = "emma.johnson@example.com", Phone = "701-555-0101", MembershipPlan = premium };
        var noah = new Member { FirstName = "Noah", LastName = "Peterson", Email = "noah.peterson@example.com", Phone = "701-555-0102", MembershipPlan = student };
        var liam = new Member { FirstName = "Liam", LastName = "Miller", Email = "liam.miller@example.com", Phone = "701-555-0104", MembershipPlan = basic };
        db.Members.AddRange(emma, noah, liam);

        var today = DateTime.Today;
        var yoga = new FitnessClass { Name = "Morning Yoga", Instructor = mike, StartTime = today.AddDays(1).AddHours(7), DurationMinutes = 60, Capacity = 15 };
        var cycle = new FitnessClass { Name = "Cycle", Instructor = sarah, StartTime = today.AddDays(1).AddHours(17), DurationMinutes = 45, Capacity = 12 };
        var hiit = new FitnessClass { Name = "HIIT", Instructor = sarah, StartTime = today.AddDays(2).AddHours(12), DurationMinutes = 30, Capacity = 2 };
        db.FitnessClasses.AddRange(yoga, cycle, hiit);

        db.ClassBookings.AddRange(
            new ClassBooking { FitnessClass = yoga, Member = emma },
            new ClassBooking { FitnessClass = hiit, Member = noah },
            new ClassBooking { FitnessClass = hiit, Member = liam });
        db.SaveChanges();

        // Demo logins. Password for all: Password1!
        var hasher = new PasswordHasher<AppUser>();
        var users = new List<AppUser>
        {
            new() { Username = "admin", Role = Roles.Admin },
            new() { Username = "emma", Role = Roles.Member, MemberId = emma.Id },
            new() { Username = "noah", Role = Roles.Member, MemberId = noah.Id }
        };
        foreach (var u in users) u.PasswordHash = hasher.HashPassword(u, "Password1!");
        db.AppUsers.AddRange(users);
        db.SaveChanges();
    }
}
