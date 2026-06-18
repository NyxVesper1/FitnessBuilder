using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Models;
using WpfApp1.Services;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace WpfApp1.ViewModels;

public partial class ProgressViewModel : BaseViewModel
{
    private readonly WorkoutService _workoutService;
    private readonly ExerciseService _exerciseService;

    [ObservableProperty]
    private ObservableCollection<Exercise> _exercises = new();

    [ObservableProperty]
    private Exercise? _selectedExercise;

    [ObservableProperty]
    private ISeries[] _series = Array.Empty<ISeries>();

    [ObservableProperty]
    private Axis[] _xAxes = new[]
    {
        new Axis { Name = "Date", Labels = Array.Empty<string>() }
    };

    [ObservableProperty]
    private Axis[] _yAxes = new[]
    {
        new Axis { Name = "Weight (kg)" },
        new Axis { Name = "Reps", Position = AxisPosition.End }
    };

    public ProgressViewModel(WorkoutService workoutService, ExerciseService exerciseService)
    {
        _workoutService = workoutService;
        _exerciseService = exerciseService;
        Title = "Progress";
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        var list = await _exerciseService.GetAllAsync();
        Exercises = new ObservableCollection<Exercise>(list);
    }

    [RelayCommand]
    private async Task LoadChartAsync()
    {
        if (SelectedExercise == null) return;

        var logs = await _workoutService.GetProgressForExerciseAsync(SelectedExercise.Id);
        if (!logs.Any())
        {
            Series = Array.Empty<ISeries>();
            return;
        }

        var labels = logs.Select(l => l.LoggedAt.ToString("MM/dd", CultureInfo.InvariantCulture)).ToArray();
        var weightValues = logs.Select(l => l.ActualWeight).ToArray();
        var repsValues = logs.Select(l => (double)l.ActualReps).ToArray();

        XAxes = new[]
        {
            new Axis { Name = "Date", Labels = labels }
        };

        Series = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = weightValues,
                Name = "Weight (kg)",
                ScalesYAt = 0,
                Stroke = new SolidColorPaint(SKColors.DodgerBlue, 3),
                GeometrySize = 8,
                GeometryFill = new SolidColorPaint(SKColors.White),
                GeometryStroke = new SolidColorPaint(SKColors.DodgerBlue, 2)
            },
            new LineSeries<double>
            {
                Values = repsValues,
                Name = "Reps",
                ScalesYAt = 1,
                Stroke = new SolidColorPaint(SKColors.OrangeRed, 3),
                GeometrySize = 8,
                GeometryFill = new SolidColorPaint(SKColors.White),
                GeometryStroke = new SolidColorPaint(SKColors.OrangeRed, 2)
            }
        };
    }

    partial void OnSelectedExerciseChanged(Exercise? value)
    {
        if (value != null)
            LoadChartCommand.Execute(null);
    }
}
