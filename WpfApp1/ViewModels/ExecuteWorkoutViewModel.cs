using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class ExecuteWorkoutViewModel : BaseViewModel
{
    private readonly WorkoutService _workoutService;
    private readonly DateTime _startTime;

    public event Action? NavigateBack;

    [ObservableProperty]
    private Workout _workout;

    [ObservableProperty]
    private ObservableCollection<ExerciseLogEntry> _entries = new();

    [ObservableProperty]
    private string _elapsedTime = "00:00";

    private System.Timers.Timer? _timer;

    public ExecuteWorkoutViewModel(WorkoutService workoutService, Workout workout)
    {
        _workoutService = workoutService;
        _workout = workout;
        _startTime = DateTime.Now;
        Title = $"Execute: {workout.Name}";

        foreach (var we in workout.WorkoutExercises.OrderBy(x => x.OrderIndex))
        {
            Entries.Add(new ExerciseLogEntry(we));
        }

        StartTimer();
    }

    private void StartTimer()
    {
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (_, _) =>
        {
            var elapsed = DateTime.Now - _startTime;
            var text = $"{(int)elapsed.TotalMinutes:D2}:{elapsed.Seconds:D2}";
            Application.Current.Dispatcher.Invoke(() => ElapsedTime = text, DispatcherPriority.Background);
        };
        _timer.Start();
    }

    [RelayCommand]
    private async Task FinishAsync()
    {
        _timer?.Stop();
        var duration = (int)(DateTime.Now - _startTime).TotalMinutes;

        foreach (var entry in Entries)
        {
            var log = new ProgressLog
            {
                WorkoutExerciseId = entry.WorkoutExercise.Id,
                ActualSets = entry.ActualSets,
                ActualReps = entry.ActualReps,
                ActualWeight = entry.ActualWeight,
                Notes = entry.Notes,
                LoggedAt = DateTime.Now
            };
            await _workoutService.SaveProgressLogAsync(log);
        }

        await _workoutService.MarkWorkoutCompletedAsync(Workout.Id, duration);
        NavigateBack?.Invoke();
    }

    [RelayCommand]
    private void Cancel()
    {
        _timer?.Stop();
        NavigateBack?.Invoke();
    }
}

public partial class ExerciseLogEntry : ObservableObject
{
    public WorkoutExercise WorkoutExercise { get; }
    public string ExerciseName => WorkoutExercise.Exercise?.Name ?? "Unknown";
    public int PlannedSets => WorkoutExercise.Sets;
    public int PlannedReps => WorkoutExercise.Reps;
    public double PlannedWeight => WorkoutExercise.Weight;

    [ObservableProperty] private int _actualSets;
    [ObservableProperty] private int _actualReps;
    [ObservableProperty] private double _actualWeight;
    [ObservableProperty] private string _notes = string.Empty;

    public ExerciseLogEntry(WorkoutExercise we)
    {
        WorkoutExercise = we;
        _actualSets = we.Sets;
        _actualReps = we.Reps;
        _actualWeight = we.Weight;
    }
}
