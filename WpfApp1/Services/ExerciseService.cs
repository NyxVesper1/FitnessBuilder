using WpfApp1.Data;
using WpfApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1.Services;

public class ExerciseService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ExerciseService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    public async Task<List<Exercise>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Exercises.OrderBy(e => e.Name).ToListAsync();
    }

    public async Task<List<Exercise>> GetFilteredAsync(string? type, string? muscleGroup)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var q = db.Exercises.AsQueryable();
        if (!string.IsNullOrEmpty(type)) q = q.Where(e => e.Type == type);
        if (!string.IsNullOrEmpty(muscleGroup)) q = q.Where(e => e.MuscleGroup == muscleGroup);
        return await q.OrderBy(e => e.Name).ToListAsync();
    }

    public async Task AddAsync(Exercise exercise)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Exercises.Add(exercise);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Exercise exercise)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Exercises.Update(exercise);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var ex = await db.Exercises.FindAsync(id);
        if (ex != null)
        {
            db.Exercises.Remove(ex);
            await db.SaveChangesAsync();
        }
    }

    public List<string> GetTypes() => new() { "Strength", "Cardio", "Flexibility" };

    public List<string> GetMuscleGroups() => new()
    {
        "Chest", "Back", "Legs", "Shoulders", "Arms", "Core", "Full Body"
    };
}
