
using System;
using System.Collections.Generic;
using System.IO;

public class ActivityLog
{
    private string _fileName = "mindfulness_log.txt";

    private Dictionary<string, int> _activityCounts =
        new Dictionary<string, int>();

    private Dictionary<string, int> _activitySeconds =
        new Dictionary<string, int>();

    public ActivityLog()
    {
        LoadLog();
    }

    public void RecordActivity(string name, int duration)
    {
        if (!_activityCounts.ContainsKey(name))
        {
            _activityCounts[name] = 0;
            _activitySeconds[name] = 0;
        }

        _activityCounts[name]++;
        _activitySeconds[name] += duration;

        SaveLog();
    }

    private void SaveLog()
    {
        List<string> lines = new List<string>();

        foreach (string name in _activityCounts.Keys)
        {
            lines.Add(
                $"{name}|{_activityCounts[name]}|{_activitySeconds[name]}"
            );
        }

        try
        {
            File.WriteAllLines(_fileName, lines);
        }
        catch (IOException)
        {
            Console.WriteLine("Unable to save the activity log.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Permission denied when saving the log.");
        }
    }

    private void LoadLog()
    {
        if (!File.Exists(_fileName))
        {
            return;
        }

        try
        {
            foreach (string line in File.ReadAllLines(_fileName))
            {
                string[] parts = line.Split('|');

                if (parts.Length == 3 &&
                    int.TryParse(parts[1], out int count) &&
                    int.TryParse(parts[2], out int seconds) &&
                    count >= 0 && seconds >= 0)
                {
                    _activityCounts[parts[0]] = count;
                    _activitySeconds[parts[0]] = seconds;
                }
            }
        }
        catch (IOException)
        {
            Console.WriteLine("Unable to load the activity log.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Permission denied when loading the log.");
        }
    }

    public void DisplayStatistics()
    {
        Console.Clear();

        Console.WriteLine("===== Mindfulness Statistics =====");
        Console.WriteLine();

        int totalSessions = 0;
        int totalSeconds = 0;

        if (_activityCounts.Count == 0)
        {
            Console.WriteLine("No activities have been completed yet.");
        }

        foreach (string name in _activityCounts.Keys)
        {
            Console.WriteLine(name);
            Console.WriteLine($"  Sessions completed: {_activityCounts[name]}");
            Console.WriteLine($"  Time spent: {_activitySeconds[name]} seconds");
            Console.WriteLine();

            totalSessions += _activityCounts[name];
            totalSeconds += _activitySeconds[name];
        }

        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Total sessions: {totalSessions}");
        Console.WriteLine($"Total mindfulness time: {totalSeconds} seconds");
        Console.WriteLine($"Total minutes: {totalSeconds / 60.0:F2}");

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }
}
