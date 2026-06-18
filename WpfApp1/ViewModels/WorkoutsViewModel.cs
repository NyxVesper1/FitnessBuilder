using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class WorkoutsViewModel : BaseViewModel
{
    private readonly WorkoutService _workoutService;
    private readonly ExerciseService _exerciseService;

    public event Action<WorkoutDetailViewModel>? NavigateToDetail;
    public event Action<ExecuteWorkoutViewModel>? NavigateToExecute;

    [ObservableProperty]
    private ObservableCollection<Workout> _workouts = new();

    [ObservableProperty]
    private Workout? _selectedWorkout;

    [ObservableProperty]
    private DateTime? _filterFrom;

    [ObservableProperty]
    private DateTime? _filterTo;

    [ObservableProperty]
    private string _filterStatus = "All";

    [ObservableProperty]
    private string _filterExerciseType = "All";

    public List<string> StatusOptions => new() { "All", "Completed", "Pending" };
    public List<string> ExerciseTypeOptions => new List<string> { "All" }.Concat(_exerciseService.GetTypes()).ToList();

    public WorkoutsViewModel(WorkoutService workoutService, ExerciseService exerciseService)
    {
        _workoutService = workoutService;
        _exerciseService = exerciseService;
        Title = "Workouts";
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        bool? completed = FilterStatus == "Completed" ? true : FilterStatus == "Pending" ? false : null;
        string? exerciseType = FilterExerciseType == "All" ? null : FilterExerciseType;
        var list = await _workoutService.GetFilteredAsync(FilterFrom, FilterTo, completed, exerciseType);
        Workouts = new ObservableCollection<Workout>(list);
        IsBusy = false;
    }

    [RelayCommand]
    private async Task FilterAsync() => await LoadAsync();

    [RelayCommand]
    private async Task NewWorkoutAsync()
    {
        var workout = new Workout { Name = "New Workout", Date = DateTime.Today };
        await _workoutService.AddAsync(workout);
        var full = await _workoutService.GetByIdAsync(workout.Id);
        if (full == null) return;
        var exercises = await _exerciseService.GetAllAsync();
        var vm = new WorkoutDetailViewModel(_workoutService, full, exercises);
        NavigateToDetail?.Invoke(vm);
    }

    [RelayCommand]
    private async Task OpenDetailAsync()
    {
        if (SelectedWorkout == null) return;
        var full = await _workoutService.GetByIdAsync(SelectedWorkout.Id);
        if (full == null) return;
        var exercises = await _exerciseService.GetAllAsync();
        var vm = new WorkoutDetailViewModel(_workoutService, full, exercises);
        NavigateToDetail?.Invoke(vm);
    }

    [RelayCommand]
    private async Task ExecuteWorkoutAsync()
    {
        if (SelectedWorkout == null) return;
        var full = await _workoutService.GetByIdAsync(SelectedWorkout.Id);
        if (full == null) return;
        var vm = new ExecuteWorkoutViewModel(_workoutService, full);
        NavigateToExecute?.Invoke(vm);
    }

    [RelayCommand]
    private async Task DeleteWorkoutAsync()
    {
        if (SelectedWorkout == null) return;
        await _workoutService.DeleteAsync(SelectedWorkout.Id);
        await LoadAsync();
    }
}
