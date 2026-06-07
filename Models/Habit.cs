using System.ComponentModel;

namespace HabitTracker.Models;

public class Habit : INotifyPropertyChanged
{
    private string name = "";
    private int streak;
    private bool completedToday;
    private Color cardColor = Color.FromArgb("#2D2D2D");

    public string Name
    {
        get => name;
        set
        {
            name = value;
            OnPropertyChanged(nameof(Name));
        }
    }

    public int Streak
    {
        get => streak;
        set
        {
            streak = value;
            OnPropertyChanged(nameof(Streak));
        }
    }

    public bool CompletedToday
    {
        get => completedToday;
        set
        {
            completedToday = value;
            OnPropertyChanged(nameof(CompletedToday));
        }
    }

    public Color CardColor
    {
        get => cardColor;
        set
        {
            cardColor = value;
            OnPropertyChanged(nameof(CardColor));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}