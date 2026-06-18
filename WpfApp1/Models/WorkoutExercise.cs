namespace WpfApp1.Models;

public class WorkoutExercise
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public int Sets { get; set; } = 3;
    public int Reps { get; set; } = 10;
    public double Weight { get; set; }
    public int OrderIndex { get; set; }

    public Workout Workout { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
    public ICollection<ProgressLog> ProgressLogs { get; set; } = new List<ProgressLog>();
}
