// Holds the list of goals and the score, and runs the menu.
public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    // Creativity: every 1000 points is a new level with a title.
    private const int PointsPerLevel = 1000;
    private string[] _titles = { "Beginner", "Apprentice", "Adventurer", "Hero", "Champion", "Legend" };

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
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please choose 1-6.");
                    break;
            }
        }
    }

    private int GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private string GetTitle()
    {
        int index = Math.Clamp(GetLevel() - 1, 0, _titles.Length - 1);
        return _titles[index];
    }

    public void DisplayPlayerInfo()
    {
        int pointsIntoLevel = _score % PointsPerLevel;
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()} {GetTitle()} ({pointsIntoLevel}/{PointsPerLevel} to next level)");
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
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
            Console.WriteLine("Please choose 1-3.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ReadNumber("What is the amount of points associated with this goal? ", 0);

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadNumber("How many times does this goal need to be accomplished for a bonus? ", 1);
            int bonus = ReadNumber("What is the bonus for accomplishing it that many times? ", 0);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }

        int choice = ReadNumber("Which goal did you accomplish? ", 1);
        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("That goal number doesn't exist.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = _goals[choice - 1].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
            Console.WriteLine($"You now have {_score} points.");
        }

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()} {GetTitle()}! ***");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Please enter a filename.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine("Goals saved.");
        }
        catch (Exception)
        {
            Console.WriteLine("Could not save to that file.");
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine("That file doesn't exist.");
            return;
        }

        // Build into new variables first so a bad file doesn't wipe the current goals.
        List<Goal> loadedGoals = new List<Goal>();
        int loadedScore;

        try
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0)
            {
                Console.WriteLine("That file is empty.");
                return;
            }

            loadedScore = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] typeAndData = lines[i].Split(":", 2);
                string type = typeAndData[0];
                string[] parts = typeAndData[1].Split("|");

                if (type == "SimpleGoal")
                {
                    loadedGoals.Add(new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])));
                }
                else if (type == "EternalGoal")
                {
                    loadedGoals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
                }
                else if (type == "ChecklistGoal")
                {
                    loadedGoals.Add(new ChecklistGoal(parts[0], parts[1], int.Parse(parts[2]),
                        int.Parse(parts[4]), int.Parse(parts[3]), int.Parse(parts[5])));
                }
            }
        }
        catch (Exception)
        {
            Console.WriteLine("That file isn't a valid goal file.");
            return;
        }

        _goals = loadedGoals;
        _score = loadedScore;
        Console.WriteLine("Goals loaded.");
    }

    // Keeps asking until the user types a whole number that is at least min.
    private int ReadNumber(string prompt, int min)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int number) && number >= min)
            {
                return number;
            }
            Console.WriteLine($"Please enter a whole number of {min} or more.");
        }
    }

    // Keeps asking until the user types non-empty text without "|" (used in the save file).
    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(text) && !text.Contains("|"))
            {
                return text;
            }
            Console.WriteLine("Please enter some text without the \"|\" character.");
        }
    }
}
