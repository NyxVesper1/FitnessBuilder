using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class WorkoutDetailViewModel : BaseViewModel
{
    private readonly WorkoutService _workoutService;

    public event Action? NavigateBack;

    [ObservableProperty]
    private Workout _workout;

    [ObservableProperty]
    private ObservableCollection<WorkoutExercise> _workoutExercises = new();

    [ObservableProperty]
    private ObservableCollection<Exercise> _availableExercises = new();

    [ObservableProperty]
    private Exercise? _selectedExerciseToAdd;

    [ObservableProperty]
    private int _addSets = 3;

    [ObservableProperty]
    private int _addReps = 10;

    [ObservableProperty]
    private double _addWeight;

    [ObservableProperty]
    private WorkoutExercise? _selectedWorkoutExercise;

    public WorkoutDetailViewModel(WorkoutService workoutService, Workout workout, List<Exercise> exercises)
    {
        _workoutService = workoutService;
        _workout = workout;
        Title = $"Edit: {workout.Name}";
        WorkoutExercises = new ObservableCollection<WorkoutExercise>(workout.WorkoutExercises.OrderBy(we => we.OrderIndex));
        AvailableExercises = new ObservableCollection<Exercise>(exercises);
    }

    [RelayCommand]
    private async Task AddExerciseAsync()
    {
        if (SelectedExerciseToAdd == null) return;
        await _workoutService.AddExerciseToWorkoutAsync(
            Workout.Id, SelectedExerciseToAdd.Id, AddSets, AddReps, AddWeight);
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task RemoveExerciseAsync()
    {
        if (SelectedWorkoutExercise == null) return;
        await _workoutService.RemoveExerciseFromWorkoutAsync(SelectedWorkoutExercise.Id);
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task SaveWorkoutAsync()
    {
        await _workoutService.UpdateAsync(Workout);
        NavigateBack?.Invoke();
    }

    [RelayCommand]
    private void Cancel() => NavigateBack?.Invoke();

    private async Task RefreshAsync()
    {
        var updated = await _workoutService.GetByIdAsync(Workout.Id);
        if (updated == null) return;
        WorkoutExercises = new ObservableCollection<WorkoutExercise>(
            updated.WorkoutExercises.OrderBy(we => we.OrderIndex));
    }
}
