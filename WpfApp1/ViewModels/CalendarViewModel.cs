using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class CalendarViewModel : BaseViewModel
{
    private readonly WorkoutService _workoutService;

    [ObservableProperty]
    private int _currentYear = DateTime.Today.Year;

    [ObservableProperty]
    private int _currentMonth = DateTime.Today.Month;

    [ObservableProperty]
    private ObservableCollection<CalendarDay> _calendarDays = new();

    public string MonthYearLabel => new DateTime(CurrentYear, CurrentMonth, 1).ToString("MMMM yyyy");

    public CalendarViewModel(WorkoutService workoutService)
    {
        _workoutService = workoutService;
        Title = "Calendar";
    }

    [RelayCommand]
    public async Task LoadAsync() => await BuildCalendarAsync();

    [RelayCommand]
    private async Task PreviousMonthAsync()
    {
        if (CurrentMonth == 1) { CurrentMonth = 12; CurrentYear--; }
        else CurrentMonth--;
        OnPropertyChanged(nameof(MonthYearLabel));
        await BuildCalendarAsync();
    }

    [RelayCommand]
    private async Task NextMonthAsync()
    {
        if (CurrentMonth == 12) { CurrentMonth = 1; CurrentYear++; }
        else CurrentMonth++;
        OnPropertyChanged(nameof(MonthYearLabel));
        await BuildCalendarAsync();
    }

    private async Task BuildCalendarAsync()
    {
        var workoutDates = await _workoutService.GetWorkoutDatesForMonthAsync(CurrentYear, CurrentMonth);
        var workoutDayNumbers = workoutDates.Select(d => d.Day).ToHashSet();

        var days = new ObservableCollection<CalendarDay>();

        var firstDay = new DateTime(CurrentYear, CurrentMonth, 1);
        var offset = (int)firstDay.DayOfWeek;
        if (offset == 0) offset = 7;
        offset--;

        for (int i = 0; i < offset; i++)
            days.Add(new CalendarDay { DayNumber = 0 });

        int daysInMonth = DateTime.DaysInMonth(CurrentYear, CurrentMonth);
        for (int d = 1; d <= daysInMonth; d++)
        {
            days.Add(new CalendarDay
            {
                DayNumber = d,
                HasWorkout = workoutDayNumbers.Contains(d),
                IsToday = d == DateTime.Today.Day && CurrentMonth == DateTime.Today.Month && CurrentYear == DateTime.Today.Year
            });
        }

        CalendarDays = days;
    }
}

public class CalendarDay
{
    public int DayNumber { get; set; }
    public bool HasWorkout { get; set; }
    public bool IsToday { get; set; }
    public bool IsEmpty => DayNumber == 0;
}
