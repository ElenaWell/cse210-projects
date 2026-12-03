
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private List<AchievementBadge> _badges;
    private int _score;
    private int _totalEvents;
    private int _eternalEvents;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _badges = new List<AchievementBadge>();
        _score = 0;
        _totalEvents = 0;
        _eternalEvents = 0;

        InitializeBadges();
    }

    private void InitializeBadges()
    {
        _badges.Clear();

        _badges.Add(new AchievementBadge(
            "First Steps", "Record your first goal event."));

        _badges.Add(new AchievementBadge(
            "Goal Getter", "Earn 500 points."));

        _badges.Add(new AchievementBadge(
            "Dedicated Soul", "Earn 1,000 points."));

        _badges.Add(new AchievementBadge(
            "Eternal Champion", "Record 10 eternal goal events."));

        _badges.Add(new AchievementBadge(
            "Quest Master", "Complete 5 goals."));
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== ETERNAL QUEST ==========");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Display Player Score");
            Console.WriteLine("7. Display Achievement Badges");
            Console.WriteLine("8. Quit");
            Console.Write("\nSelect an option: ");

            int choice = ReadInt();

            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;

                case 2:
                    ListGoalDetails();
                    break;

                case 3:
                    SaveGoals();
                    break;

                case 4:
                    LoadGoals();
                    break;

                case 5:
                    RecordEvent();
                    break;

                case 6:
                    DisplayPlayerInfo();
                    break;

                case 7:
                    DisplayAchievementBadges();
                    break;

                case 8:
                    running = false;
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private int ReadInt()
    {
        int number;

        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Please enter a valid number: ");
        }

        return number;
    }

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private void CreateGoal()
    {
        Console.WriteLine("\nChoose a goal type:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select a goal type: ");
        int choice = ReadInt();

        if (choice < 1 || choice > 3)
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadText("Enter goal name: ");
        string description = ReadText("Enter goal description: ");

        Console.Write("Enter points: ");
        int points = ReadInt();

        if (points < 0)
        {
            Console.WriteLine("Points cannot be negative.");
            return;
        }

        Goal newGoal;

        if (choice == 1)
        {
            newGoal = new SimpleGoal(name, description, points);
        }
        else if (choice == 2)
        {
            newGoal = new EternalGoal(name, description, points);
        }
        else
        {
            Console.Write("Enter target count: ");
            int targetCount = ReadInt();

            Console.Write("Enter bonus points: ");
            int bonusPoints = ReadInt();

            if (targetCount <= 0 || bonusPoints < 0)
            {
                Console.WriteLine("Invalid target or bonus points.");
                return;
            }

            newGoal = new ChecklistGoal(
                name, description, points, targetCount, bonusPoints);
        }

        _goals.Add(newGoal);

        Console.WriteLine("Goal created successfully!");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("\nYour Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("\n========== YOUR GOALS ==========");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You haven't created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void DisplayPlayerInfo()
    {
        Console.WriteLine("\n========== PLAYER SCORE ==========");
        Console.WriteLine($"Total Points: {_score}");
    }

    private void DisplayAchievementBadges()
    {
        Console.WriteLine("\n========== ACHIEVEMENT BADGES ==========");

        foreach (AchievementBadge badge in _badges)
        {
            Console.WriteLine(badge.GetDetailsString());
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        ListGoalNames();

        Console.Write("\nWhich goal did you accomplish? ");
        int choice = ReadInt();

        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete() && !(selectedGoal is EternalGoal))
        {
            Console.WriteLine("This goal has already been completed!");
            return;
        }

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;
        _totalEvents++;

        if (selectedGoal is EternalGoal)
        {
            _eternalEvents++;
        }

        Console.WriteLine($"Congratulations! You earned {earnedPoints} points.");

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("Goal completed!");
        }

        UpdateAchievementBadges();
    }

    private void UpdateAchievementBadges()
    {
        int completedGoals = 0;

        foreach (Goal goal in _goals)
        {
            if (goal.IsComplete())
            {
                completedGoals++;
            }
        }

        if (_totalEvents >= 1)
        {
            _badges[0].Unlock();
        }

        if (_score >= 500)
        {
            _badges[1].Unlock();
        }

        if (_score >= 1000)
        {
            _badges[2].Unlock();
        }

        if (_eternalEvents >= 10)
        {
            _badges[3].Unlock();
        }

        if (completedGoals >= 5)
        {
            _badges[4].Unlock();
        }
    }

    private void SaveGoals()
    {
        string fileName = ReadText(
            "Enter file name (press Enter for goals.txt): ");

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = "goals.txt";
        }

        List<string> lines = new List<string>();

        lines.Add($"Score|{_score}");
        lines.Add($"Stats|{_totalEvents}|{_eternalEvents}");

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        foreach (AchievementBadge badge in _badges)
        {
            lines.Add($"Badge|{badge.GetStringRepresentation()}");
        }

        try
        {
            File.WriteAllLines(fileName, lines);
            Console.WriteLine("Goals and progress saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving file: {ex.Message}");
        }
    }

    private void LoadGoals()
    {
        string fileName = ReadText(
            "Enter file name (press Enter for goals.txt): ");

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = "goals.txt";
        }

        if (!File.Exists(fileName))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(fileName);

            _goals.Clear();
            _score = 0;
            _totalEvents = 0;
            _eternalEvents = 0;

            InitializeBadges();

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                switch (parts[0])
                {
                    case "Score":
                        _score = int.Parse(parts[1]);
                        break;

                    case "Stats":
                        _totalEvents = int.Parse(parts[1]);
                        _eternalEvents = int.Parse(parts[2]);
                        break;

                    case "SimpleGoal":
                        _goals.Add(new SimpleGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3])
                        ));

                        if (bool.Parse(parts[4]))
                        {
                            _goals[_goals.Count - 1].RecordEvent();
                        }
                        break;

                    case "EternalGoal":
                        _goals.Add(new EternalGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3])
                        ));
                        break;

                    case "ChecklistGoal":
                        _goals.Add(new ChecklistGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3]),
                            int.Parse(parts[4]),
                            int.Parse(parts[6])
                        ));

                        int completedCount = int.Parse(parts[5]);

                        for (int i = 0; i < completedCount; i++)
                        {
                            _goals[_goals.Count - 1].RecordEvent();
                        }
                        break;

                    case "Badge":
                        if (bool.Parse(parts[3]))
                        {
                            foreach (AchievementBadge badge in _badges)
                            {
                                if (badge.GetName() == parts[1])
                                {
                                    badge.Unlock();
                                }
                            }
                        }
                        break;
                }
            }

            Console.WriteLine("Goals and progress loaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading file: {ex.Message}");
        }
    }
}
