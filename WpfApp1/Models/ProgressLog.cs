namespace WpfApp1.Models;

public class ProgressLog
{
    public int Id { get; set; }
    public int WorkoutExerciseId { get; set; }
    public int ActualSets { get; set; }
    public int ActualReps { get; set; }
    public double ActualWeight { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; } = DateTime.Now;

    public WorkoutExercise WorkoutExercise { get; set; } = null!;
}
