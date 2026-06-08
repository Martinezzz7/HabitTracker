using HabitTracker.Models;
using HabitTracker.Services;
using System.Collections.ObjectModel;

namespace HabitTracker;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Habit> Habits { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Habits = new ObservableCollection<Habit>();

        BindingContext = this;

        LoadHabits();
    }

    private async void OnAddHabitClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync(
            "Nowy nawyk",
            "Podaj nazwę nawyku:");

        if (!string.IsNullOrWhiteSpace(name))
        {
            Habits.Add(new Habit
            {
                Name = name,
                Streak = 0
            });

            await SaveHabits();
        }

        UpdateStats();
    }

    private async void OnDeleteHabitClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;

        Habit habit =
            (Habit)button.CommandParameter;

        Habits.Remove(habit);

        await SaveHabits();

        UpdateStats();
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        bool confirm =
            await DisplayAlert(
                "Reset danych",
                "Usunąć wszystkie zapisane nawyki?",
                "Tak",
                "Nie");

        if (!confirm)
            return;

        Habits.Clear();

        HabitStorageService.DeleteData();

        UpdateStats();
    }

    private async void OnHabitCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        CheckBox checkBox =
            (CheckBox)sender;

        Habit habit =
            (Habit)checkBox.BindingContext;

        if (e.Value)
        {
            habit.CompletedToday = true;

            if (habit.Streak == 0)
                habit.Streak = 1;

            habit.CardColor =
                Color.FromArgb("#1F6F3D");
        }
        else
        {
            habit.CompletedToday = false;
            habit.Streak = 0;

            habit.CardColor =
                Color.FromArgb("#2D2D2D");
        }

        await SaveHabits();

        UpdateStats();
    }

    private async void LoadHabits()
    {
        var habits =
            await HabitStorageService.LoadHabitsAsync();

        foreach (var habit in habits)
        {
            Habits.Add(habit);
        }

        UpdateStats();
    }

    private async Task SaveHabits()
    {
        await HabitStorageService.SaveHabitsAsync(
            Habits.ToList());
    }

    private void UpdateStats()
    {
        int completed =
            Habits.Count(h => h.CompletedToday);

        StatsLabel.Text =
            $"Wykonano dziś: {completed}/{Habits.Count}";
    }
}