using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfApp1.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly ExercisesViewModel _exercisesVm;
    private readonly WorkoutsViewModel _workoutsVm;
    private readonly ProgressViewModel _progressVm;
    private readonly CalendarViewModel _calendarVm;
    private readonly StatisticsViewModel _statisticsVm;

    [ObservableProperty]
    private BaseViewModel _currentViewModel;

    public MainViewModel(
        ExercisesViewModel exercisesVm,
        WorkoutsViewModel workoutsVm,
        ProgressViewModel progressVm,
        CalendarViewModel calendarVm,
        StatisticsViewModel statisticsVm)
    {
        _exercisesVm = exercisesVm;
        _workoutsVm = workoutsVm;
        _progressVm = progressVm;
        _calendarVm = calendarVm;
        _statisticsVm = statisticsVm;
        _currentViewModel = _workoutsVm;
    }

    [RelayCommand]
    private void NavigateToWorkouts()
    {
        _workoutsVm.LoadCommand.Execute(null);
        CurrentViewModel = _workoutsVm;
    }

    [RelayCommand]
    private void NavigateToExercises()
    {
        _exercisesVm.LoadCommand.Execute(null);
        CurrentViewModel = _exercisesVm;
    }

    [RelayCommand]
    private void NavigateToProgress()
    {
        _progressVm.LoadCommand.Execute(null);
        CurrentViewModel = _progressVm;
    }

    [RelayCommand]
    private void NavigateToCalendar()
    {
        _calendarVm.LoadCommand.Execute(null);
        CurrentViewModel = _calendarVm;
    }

    [RelayCommand]
    private void NavigateToStatistics()
    {
        _statisticsVm.LoadCommand.Execute(null);
        CurrentViewModel = _statisticsVm;
    }

    public void NavigateToWorkoutDetail(WorkoutDetailViewModel vm)
    {
        CurrentViewModel = vm;
    }

    public void NavigateToExecuteWorkout(ExecuteWorkoutViewModel vm)
    {
        CurrentViewModel = vm;
    }
}
