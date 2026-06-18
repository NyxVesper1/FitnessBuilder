using WpfApp1.Data;
using WpfApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1.Services;

public class WorkoutService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public WorkoutService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    public async Task<List<Workout>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Workouts
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.Exercise)
            .OrderByDescending(w => w.Date)
            .ToListAsync();
    }

    public async Task<List<Workout>> GetFilteredAsync(DateTime? from, DateTime? to, bool? isCompleted, string? exerciseType = null)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var q = db.Workouts
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.Exercise)
            .AsQueryable();

        if (from.HasValue) q = q.Where(w => w.Date >= from.Value);
        if (to.HasValue) q = q.Where(w => w.Date <= to.Value);
        if (isCompleted.HasValue) q = q.Where(w => w.IsCompleted == isCompleted.Value);
        if (!string.IsNullOrEmpty(exerciseType))
            q = q.Where(w => w.WorkoutExercises.Any(we => we.Exercise.Type == exerciseType));

        return await q.OrderByDescending(w => w.Date).ToListAsync();
    }

    public async Task<Workout?> GetByIdAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Workouts
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.Exercise)
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.ProgressLogs)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Workout> AddAsync(Workout workout)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Workouts.Add(workout);
        await db.SaveChangesAsync();
        return workout;
    }

    public async Task UpdateAsync(Workout workout)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Workouts.Update(workout);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var w = await db.Workouts.FindAsync(id);
        if (w != null)
        {
            db.Workouts.Remove(w);
            await db.SaveChangesAsync();
        }
    }

    public async Task AddExerciseToWorkoutAsync(int workoutId, int exerciseId, int sets, int reps, double weight)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var maxOrder = await db.WorkoutExercises
            .Where(we => we.WorkoutId == workoutId)
            .Select(we => (int?)we.OrderIndex)
            .MaxAsync() ?? 0;

        var we = new WorkoutExercise
        {
            WorkoutId = workoutId,
            ExerciseId = exerciseId,
            Sets = sets,
            Reps = reps,
            Weight = weight,
            OrderIndex = maxOrder + 1
        };
        db.WorkoutExercises.Add(we);
        await db.SaveChangesAsync();
    }

    public async Task RemoveExerciseFromWorkoutAsync(int workoutExerciseId)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var we = await db.WorkoutExercises.FindAsync(workoutExerciseId);
        if (we != null)
        {
            db.WorkoutExercises.Remove(we);
            await db.SaveChangesAsync();
        }
    }

    public async Task SaveProgressLogAsync(ProgressLog log)
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.ProgressLogs.Add(log);
        await db.SaveChangesAsync();
    }

    public async Task MarkWorkoutCompletedAsync(int workoutId, int duration)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var w = await db.Workouts.FindAsync(workoutId);
        if (w != null)
        {
            w.IsCompleted = true;
            w.Duration = duration;
            await db.SaveChangesAsync();
        }
    }

    public async Task<List<ProgressLog>> GetProgressForExerciseAsync(int exerciseId)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.ProgressLogs
            .Include(pl => pl.WorkoutExercise)
            .Where(pl => pl.WorkoutExercise.ExerciseId == exerciseId)
            .OrderBy(pl => pl.LoggedAt)
            .ToListAsync();
    }

    public async Task<List<DateTime>> GetWorkoutDatesForMonthAsync(int year, int month)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Workouts
            .Where(w => w.Date.Year == year && w.Date.Month == month)
            .Select(w => w.Date)
            .ToListAsync();
    }

    public async Task<(double totalTonnage, int workoutCount)> GetMonthlyStatsAsync(int year, int month)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var logs = await db.ProgressLogs
            .Include(pl => pl.WorkoutExercise)
            .ThenInclude(we => we.Workout)
            .Where(pl => pl.LoggedAt.Year == year && pl.LoggedAt.Month == month)
            .ToListAsync();

        var tonnage = logs.Sum(pl => pl.ActualSets * pl.ActualReps * pl.ActualWeight);
        var workoutCount = await db.Workouts
            .CountAsync(w => w.Date.Year == year && w.Date.Month == month && w.IsCompleted);

        return (tonnage, workoutCount);
    }
}
