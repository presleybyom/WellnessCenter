using Microsoft.EntityFrameworkCore;
using WellnessCenter.Data;
using WellnessCenter.Models;

namespace WellnessCenter.Services;

public record Result(bool Success, string Message);

// Rules for class reservations and deletes.
public class CenterService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public CenterService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result> BookClassAsync(int classId, int memberId)
    {
        using var db = _factory.CreateDbContext();
        var fitnessClass = await db.FitnessClasses.FindAsync(classId);
        if (fitnessClass == null) return new(false, "Class not found.");
        if (fitnessClass.StartTime <= DateTime.Now) return new(false, "This class has already started.");
        if (await db.ClassBookings.AnyAsync(b => b.FitnessClassId == classId && b.MemberId == memberId))
            return new(false, "You are already signed up for this class.");
        if (await db.ClassBookings.CountAsync(b => b.FitnessClassId == classId) >= fitnessClass.Capacity)
            return new(false, "This class is full.");

        db.ClassBookings.Add(new ClassBooking { FitnessClassId = classId, MemberId = memberId });
        await db.SaveChangesAsync();
        return new(true, $"Reserved a spot in {fitnessClass.Name}.");
    }

    public async Task<Result> CancelBookingAsync(int classId, int memberId)
    {
        using var db = _factory.CreateDbContext();
        var booking = await db.ClassBookings.FirstOrDefaultAsync(b => b.FitnessClassId == classId && b.MemberId == memberId);
        if (booking == null) return new(false, "Reservation not found.");
        db.ClassBookings.Remove(booking);
        await db.SaveChangesAsync();
        return new(true, "Reservation cancelled.");
    }

    public async Task<Result> DeleteClassAsync(int classId)
    {
        using var db = _factory.CreateDbContext();
        var fitnessClass = await db.FitnessClasses.FindAsync(classId);
        if (fitnessClass == null) return new(false, "Class not found.");
        db.ClassBookings.RemoveRange(await db.ClassBookings.Where(b => b.FitnessClassId == classId).ToListAsync());
        db.FitnessClasses.Remove(fitnessClass);
        await db.SaveChangesAsync();
        return new(true, $"Deleted {fitnessClass.Name}.");
    }

    public async Task<Result> DeleteMemberAsync(int memberId)
    {
        using var db = _factory.CreateDbContext();
        var member = await db.Members.FindAsync(memberId);
        if (member == null) return new(false, "Member not found.");
        db.ClassBookings.RemoveRange(await db.ClassBookings.Where(b => b.MemberId == memberId).ToListAsync());
        db.AppUsers.RemoveRange(await db.AppUsers.Where(u => u.MemberId == memberId).ToListAsync());
        db.Members.Remove(member);
        await db.SaveChangesAsync();
        return new(true, $"Deleted {member.FullName}.");
    }
}
