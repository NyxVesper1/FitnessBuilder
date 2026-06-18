using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1.Data;

public class AppDbContext : DbContext
{
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<Workout> Workouts { get; set; }
    public DbSet<WorkoutExercise> WorkoutExercises { get; set; }
    public DbSet<ProgressLog> ProgressLogs { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(we => we.Workout)
            .WithMany(w => w.WorkoutExercises)
            .HasForeignKey(we => we.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(we => we.Exercise)
            .WithMany(e => e.WorkoutExercises)
            .HasForeignKey(we => we.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProgressLog>()
            .HasOne(pl => pl.WorkoutExercise)
            .WithMany(we => we.ProgressLogs)
            .HasForeignKey(pl => pl.WorkoutExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Exercise>().HasData(
            new Exercise { Id = 1, Name = "Bench Press", Type = "Strength", MuscleGroup = "Chest", Difficulty = 3, Description = "Barbell bench press on flat bench" },
            new Exercise { Id = 2, Name = "Squat", Type = "Strength", MuscleGroup = "Legs", Difficulty = 4, Description = "Barbell back squat" },
            new Exercise { Id = 3, Name = "Deadlift", Type = "Strength", MuscleGroup = "Back", Difficulty = 5, Description = "Conventional deadlift" },
            new Exercise { Id = 4, Name = "Pull-up", Type = "Strength", MuscleGroup = "Back", Difficulty = 3, Description = "Bodyweight pull-up" },
            new Exercise { Id = 5, Name = "Running", Type = "Cardio", MuscleGroup = "Full Body", Difficulty = 2, Description = "Treadmill or outdoor running" },
            new Exercise { Id = 6, Name = "Overhead Press", Type = "Strength", MuscleGroup = "Shoulders", Difficulty = 3, Description = "Barbell overhead press" },
            new Exercise { Id = 7, Name = "Plank", Type = "Flexibility", MuscleGroup = "Core", Difficulty = 2, Description = "Static core plank hold" },
            new Exercise { Id = 8, Name = "Bicep Curl", Type = "Strength", MuscleGroup = "Arms", Difficulty = 2, Description = "Dumbbell bicep curl" },
            new Exercise { Id = 9, Name = "Tricep Dip", Type = "Strength", MuscleGroup = "Arms", Difficulty = 2, Description = "Parallel bars tricep dip" },
            new Exercise { Id = 10, Name = "Lunges", Type = "Strength", MuscleGroup = "Legs", Difficulty = 2, Description = "Walking lunges with or without weight" }
        );
    }
}
