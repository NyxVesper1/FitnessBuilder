using System.Globalization;
using System.Threading;
using System.Windows;
using WpfApp1.Data;
using WpfApp1.Services;
using WpfApp1.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace WpfApp1;

public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        var culture = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddDbContextFactory<AppDbContext>(opts =>
                    opts.UseSqlite("Data Source=fitness.db"));

                services.AddSingleton<ExerciseService>();
                services.AddSingleton<WorkoutService>();

                services.AddSingleton<ExercisesViewModel>();
                services.AddSingleton<WorkoutsViewModel>();
                services.AddSingleton<ProgressViewModel>();
                services.AddSingleton<CalendarViewModel>();
                services.AddSingleton<StatisticsViewModel>();
                services.AddSingleton<MainViewModel>();

                services.AddSingleton<MainWindow>();
            })
            .Build();

        await _host.StartAsync();

        using (var scope = _host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
            await using var ctx = await db.CreateDbContextAsync();
            await ctx.Database.EnsureCreatedAsync();
        }

        var mainVm = _host.Services.GetRequiredService<MainViewModel>();
        var mainWin = _host.Services.GetRequiredService<MainWindow>();

        var workoutsVm = _host.Services.GetRequiredService<WorkoutsViewModel>();
        workoutsVm.NavigateToDetail += vm =>
        {
            vm.NavigateBack += () => mainVm.NavigateToWorkoutsCommand.Execute(null);
            mainVm.NavigateToWorkoutDetail(vm);
        };
        workoutsVm.NavigateToExecute += vm =>
        {
            vm.NavigateBack += () => mainVm.NavigateToWorkoutsCommand.Execute(null);
            mainVm.NavigateToExecuteWorkout(vm);
        };

        mainWin.DataContext = mainVm;
        mainVm.NavigateToWorkoutsCommand.Execute(null);
        mainWin.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host != null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}
