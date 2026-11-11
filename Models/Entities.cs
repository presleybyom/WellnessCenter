using System.ComponentModel.DataAnnotations;

namespace WellnessCenter.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
}

public class MembershipPlan
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    public decimal MonthlyPrice { get; set; }
}

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(50)]
    public string LastName { get; set; } = "";

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = "";

    [Phone, StringLength(20)]
    public string? Phone { get; set; }

    public DateTime JoinDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a membership plan.")]
    public int MembershipPlanId { get; set; }
    public MembershipPlan? MembershipPlan { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}

public class Instructor
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(50)]
    public string LastName { get; set; } = "";

    public string FullName => $"{FirstName} {LastName}";
}

public class FitnessClass
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Please choose an instructor.")]
    public int InstructorId { get; set; }
    public Instructor? Instructor { get; set; }

    [Required]
    public DateTime StartTime { get; set; } = DateTime.Today.AddDays(1).AddHours(9);

    [Range(15, 180, ErrorMessage = "Length must be 15 to 180 minutes.")]
    public int DurationMinutes { get; set; } = 60;

    [Range(1, 100, ErrorMessage = "Capacity must be 1 to 100.")]
    public int Capacity { get; set; } = 20;

    public List<ClassBooking> Bookings { get; set; } = new();
}

public class ClassBooking
{
    public int Id { get; set; }
    public int FitnessClassId { get; set; }
    public FitnessClass? FitnessClass { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
}

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = Roles.Member;

    public int? MemberId { get; set; }
}
