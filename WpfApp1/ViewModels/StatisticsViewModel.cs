using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class StatisticsViewModel : BaseViewModel
{
    private readonly WorkoutService _workoutService;

    [ObservableProperty]
    private int _selectedYear = DateTime.Today.Year;

    [ObservableProperty]
    private int _selectedMonth = DateTime.Today.Month;

    [ObservableProperty]
    private double _totalTonnage;

    [ObservableProperty]
    private int _workoutCount;

    [ObservableProperty]
    private double _avgTonnage;

    [ObservableProperty]
    private string _monthLabel = string.Empty;

    public List<int> Years => Enumerable.Range(DateTime.Today.Year - 3, 5).ToList();
    public List<int> Months => Enumerable.Range(1, 12).ToList();

    public StatisticsViewModel(WorkoutService workoutService)
    {
        _workoutService = workoutService;
        Title = "Statistics";
        MonthLabel = new DateTime(SelectedYear, SelectedMonth, 1).ToString("MMMM yyyy");
    }

    [RelayCommand]
    public async Task LoadAsync() => await RefreshAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        MonthLabel = new DateTime(SelectedYear, SelectedMonth, 1).ToString("MMMM yyyy");
        var (tonnage, count) = await _workoutService.GetMonthlyStatsAsync(SelectedYear, SelectedMonth);
        TotalTonnage = tonnage;
        WorkoutCount = count;
        AvgTonnage = count > 0 ? tonnage / count : 0;
        IsBusy = false;
    }
}
