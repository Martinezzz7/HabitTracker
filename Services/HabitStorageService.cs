using System.Text.Json;
using HabitTracker.Models;

namespace HabitTracker.Services;

public static class HabitStorageService
{
    private static string FilePath =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            "habits.json");

    public static async Task SaveHabitsAsync(
        List<Habit> habits)
    {
        string json =
            JsonSerializer.Serialize(
                habits,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

        await File.WriteAllTextAsync(
            FilePath,
            json);
    }

    public static async Task<List<Habit>> LoadHabitsAsync()
    {
        if (!File.Exists(FilePath))
            return new List<Habit>();

        string json =
            await File.ReadAllTextAsync(
                FilePath);

        return JsonSerializer.Deserialize<List<Habit>>(json)
               ?? new List<Habit>();
    }

    public static void DeleteData()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
        }
    }
}