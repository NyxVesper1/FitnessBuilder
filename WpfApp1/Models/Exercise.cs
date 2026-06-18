namespace WpfApp1.Models;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Strength";
    public string MuscleGroup { get; set; } = string.Empty;
    public int Difficulty { get; set; } = 1;
    public string Description { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
}
