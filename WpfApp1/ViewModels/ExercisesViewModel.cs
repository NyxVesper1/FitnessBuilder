using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels;

public partial class ExercisesViewModel : BaseViewModel
{
    private readonly ExerciseService _service;

    [ObservableProperty]
    private ObservableCollection<Exercise> _exercises = new();

    [ObservableProperty]
    private Exercise? _selectedExercise;

    [ObservableProperty]
    private string _editName = string.Empty;

    [ObservableProperty]
    private string _editType = "Strength";

    [ObservableProperty]
    private string _editMuscleGroup = string.Empty;

    [ObservableProperty]
    private int _editDifficulty = 1;

    [ObservableProperty]
    private string _editDescription = string.Empty;

    [ObservableProperty]
    private string _editVideoUrl = string.Empty;

    [ObservableProperty]
    private string _filterType = string.Empty;

    [ObservableProperty]
    private string _filterMuscleGroup = string.Empty;

    [ObservableProperty]
    private bool _isEditing;

    public List<string> ExerciseTypes => _service.GetTypes();
    public List<string> MuscleGroups => _service.GetMuscleGroups();

    public ExercisesViewModel(ExerciseService service)
    {
        _service = service;
        Title = "Exercises";
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        var list = await _service.GetFilteredAsync(
            string.IsNullOrEmpty(FilterType) ? null : FilterType,
            string.IsNullOrEmpty(FilterMuscleGroup) ? null : FilterMuscleGroup);
        Exercises = new ObservableCollection<Exercise>(list);
        IsBusy = false;
    }

    [RelayCommand]
    private async Task FilterAsync() => await LoadAsync();

    [RelayCommand]
    private void NewExercise()
    {
        SelectedExercise = null;
        EditName = string.Empty;
        EditType = "Strength";
        EditMuscleGroup = string.Empty;
        EditDifficulty = 1;
        EditDescription = string.Empty;
        EditVideoUrl = string.Empty;
        IsEditing = true;
    }

    [RelayCommand]
    private void EditExercise()
    {
        if (SelectedExercise == null) return;
        EditName = SelectedExercise.Name;
        EditType = SelectedExercise.Type;
        EditMuscleGroup = SelectedExercise.MuscleGroup;
        EditDifficulty = SelectedExercise.Difficulty;
        EditDescription = SelectedExercise.Description;
        EditVideoUrl = SelectedExercise.VideoUrl;
        IsEditing = true;
    }

    [RelayCommand]
    private async Task SaveExerciseAsync()
    {
        if (string.IsNullOrWhiteSpace(EditName)) return;

        if (SelectedExercise == null)
        {
            var ex = new Exercise
            {
                Name = EditName,
                Type = EditType,
                MuscleGroup = EditMuscleGroup,
                Difficulty = EditDifficulty,
                Description = EditDescription,
                VideoUrl = EditVideoUrl
            };
            await _service.AddAsync(ex);
        }
        else
        {
            SelectedExercise.Name = EditName;
            SelectedExercise.Type = EditType;
            SelectedExercise.MuscleGroup = EditMuscleGroup;
            SelectedExercise.Difficulty = EditDifficulty;
            SelectedExercise.Description = EditDescription;
            SelectedExercise.VideoUrl = EditVideoUrl;
            await _service.UpdateAsync(SelectedExercise);
        }

        IsEditing = false;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteExerciseAsync()
    {
        if (SelectedExercise == null) return;
        await _service.DeleteAsync(SelectedExercise.Id);
        await LoadAsync();
    }

    [RelayCommand]
    private void CancelEdit() => IsEditing = false;
}
