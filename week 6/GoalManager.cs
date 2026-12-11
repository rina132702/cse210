
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    SaveGoals();
                    break;

                case "4":
                    LoadGoals();
                    break;

                case "5":
                    RecordEvent();
                    break;

                case "6":
                    Console.WriteLine(
                        "Keep progressing on your Eternal Quest!"
                    );
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private int GetLevel()
    {
        return (_score / 500) + 1;
    }

    private string GetAchievementTitle()
    {
        int level = GetLevel();

        if (level >= 20)
        {
            return "Eternal Champion";
        }
        else if (level >= 10)
        {
            return "Master of Progress";
        }
        else if (level >= 5)
        {
            return "Dedicated Disciple";
        }
        else if (level >= 3)
        {
            return "Faithful Adventurer";
        }

        return "New Explorer";
    }

    private string GetProgressBar()
    {
        int progress = _score % 500;
        int filled = progress / 50;

        return "[" +
            new string('#', filled) +
            new string('-', 10 - filled) +
            "]";
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("          ETERNAL QUEST");
        Console.WriteLine("====================================");

        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level: {GetLevel()}");
        Console.WriteLine($"Title: {GetAchievementTitle()}");

        Console.WriteLine(
            $"Next Level: {GetProgressBar()} {_score % 500}/500 XP"
        );

        int completedGoals = 0;

        foreach (Goal goal in _goals)
        {
            if (goal.IsComplete())
            {
                completedGoals++;
            }
        }

        Console.WriteLine($"Total goals: {_goals.Count}");
        Console.WriteLine($"Completed goals: {completedGoals}");

        if (_score >= 500)
        {
            Console.WriteLine("Badge earned: First Milestone");
        }

        if (_score >= 2500)
        {
            Console.WriteLine("Badge earned: Goal Achiever");
        }

        if (_score >= 5000)
        {
            Console.WriteLine("Badge earned: Quest Master");
        }

        Console.WriteLine("====================================");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            string status = _goals[i].IsComplete()
                ? " (Completed)"
                : "";

            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetName()}{status}"
            );
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}"
            );
        }
    }

    private int ReadInteger(string prompt, int minimum)
    {
        int value;

        Console.Write(prompt);

        while (!int.TryParse(Console.ReadLine(), out value)
               || value < minimum)
        {
            Console.Write(
                $"Please enter a number of at least {minimum}: "
            );
        }

        return value;
    }

    private string ReadText(string prompt)
    {
        Console.Write(prompt);

        string value = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(value)
               || value.Contains("|"))
        {
            Console.Write(
                "Enter nonempty text without the | character: "
            );

            value = Console.ReadLine() ?? "";
        }

        return value.Trim();
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadText(
            "What is the name of your goal? "
        );

        string description = ReadText(
            "What is a short description of it? "
        );

        int points = ReadInteger(
            "What is the amount of points associated with this goal? ",
            1
        );

        switch (type)
        {
            case "1":
                _goals.Add(
                    new SimpleGoal(name, description, points)
                );
                break;

            case "2":
                _goals.Add(
                    new EternalGoal(name, description, points)
                );
                break;

            case "3":
                int target = ReadInteger(
                    "How many times does this goal need to be accomplished? ",
                    1
                );

                int bonus = ReadInteger(
                    "What is the bonus for accomplishing it that many times? ",
                    0
                );

                _goals.Add(
                    new ChecklistGoal(
                        name, description, points, target, bonus
                    )
                );
                break;
        }

        Console.WriteLine("Your new goal has been created!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        ListGoalNames();

        int selection = ReadInteger(
            "Which goal did you accomplish? ",
            1
        );

        if (selection > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[selection - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed.");
            return;
        }

        int previousLevel = GetLevel();

        // Polymorphism: the appropriate derived class
        // determines how many points are awarded.
        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine();
        Console.WriteLine(
            $"Congratulations! You have earned {earnedPoints} points!"
        );

        Console.WriteLine(
            $"You now have {_score} points."
        );

        if (GetLevel() > previousLevel)
        {
            Console.WriteLine();
            Console.WriteLine("************************************");
            Console.WriteLine("             LEVEL UP!");
            Console.WriteLine($"You reached Level {GetLevel()}!");
            Console.WriteLine($"Your title: {GetAchievementTitle()}");
            Console.WriteLine("************************************");
        }
    }

    public void SaveGoals()
    {
        string filename = ReadText(
            "What is the filename for the goal file? "
        );

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation()
                    );
                }
            }

            Console.WriteLine("Your goals have been saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unable to save goals: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        string filename = ReadText(
            "What is the filename for the goal file? "
        );

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                Console.WriteLine("The file is empty.");
                return;
            }

            int loadedScore = int.Parse(lines[0]);

            if (loadedScore < 0)
            {
                throw new FormatException("Invalid score.");
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (points <= 0)
                {
                    throw new FormatException("Invalid goal points.");
                }

                switch (type)
                {
                    case "SimpleGoal":
                        bool isComplete = bool.Parse(parts[4]);

                        loadedGoals.Add(
                            new SimpleGoal(
                                name,
                                description,
                                points,
                                isComplete
                            )
                        );
                        break;

                    case "EternalGoal":
                        loadedGoals.Add(
                            new EternalGoal(
                                name,
                                description,
                                points
                            )
                        );
                        break;

                    case "ChecklistGoal":
                        int target = int.Parse(parts[4]);
                        int bonus = int.Parse(parts[5]);
                        int amountCompleted = int.Parse(parts[6]);

                        if (target <= 0 || bonus < 0 ||
                            amountCompleted < 0 ||
                            amountCompleted > target)
                        {
                            throw new FormatException(
                                "Invalid checklist progress."
                            );
                        }

                        loadedGoals.Add(
                            new ChecklistGoal(
                                name,
                                description,
                                points,
                                target,
                                bonus,
                                amountCompleted
                            )
                        );
                        break;

                    default:
                        throw new FormatException(
                            $"Unknown goal type: {type}"
                        );
                }
            }

            // Replace existing data only after loading succeeds.
            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Your goals have been loaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unable to load goals: {ex.Message}");
        }
    }
}
