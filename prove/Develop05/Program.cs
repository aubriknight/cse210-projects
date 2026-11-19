using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<Goal> goals = new List<Goal>();
    static int score = 0;

    static void Main(string[] args)
    {
        // EXCEEDING REQUIREMENTS:
        // Added a level system
        // Every 1000 points earns a new level
        // The user's level is always displayed

        int choice = 0;

        while (choice != 6)
        {
            Console.Clear();

            Console.WriteLine($"Score: {score}");
            Console.WriteLine($"Level: {GetLevel()}");
            Console.WriteLine();

            Console.WriteLine("1. Create Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Choose: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;

                case 2:
                    ListGoals();
                    Pause();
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
            }
        }
    }

    static int GetLevel()
    {
        return (score / 1000) + 1;
    }

    static void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        int type = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Description: ");
        string desc = Console.ReadLine();

        Console.Write("Points: ");
        int points = int.Parse(Console.ReadLine());

        if (type == 1)
        {
            goals.Add(new SimpleGoal(name, desc, points));
        }
        else if (type == 2)
        {
            goals.Add(new EternalGoal(name, desc, points));
        }
        else if (type == 3)
        {
            Console.Write("Target Count: ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("Bonus Points: ");
            int bonus = int.Parse(Console.ReadLine());

            goals.Add(
                new ChecklistGoal(
                    name,
                    desc,
                    points,
                    target,
                    bonus));
        }
    }

    static void ListGoals()
    {
        Console.WriteLine();

        for (int i = 0; i < goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goals[i].GetStatus()}");
        }
    }

    static void RecordEvent()
    {
        Console.WriteLine();

        for (int i = 0; i < goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goals[i].GetName()}");
        }

        Console.Write("Which goal did you accomplish? ");
        int goalNumber = int.Parse(Console.ReadLine());

        int oldLevel = GetLevel();

        int pointsEarned = goals[goalNumber - 1].RecordEvent();

        score += pointsEarned;

        Console.WriteLine($"You earned {pointsEarned} points!");

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"LEVEL UP! You are now Level {GetLevel()}!");
        }

        Pause();
    }

    static void SaveGoals()
    {
        Console.Write("Filename: ");
        string filename = Console.ReadLine();

        using (StreamWriter output = new StreamWriter(filename))
        {
            output.WriteLine(score);

            foreach (Goal goal in goals)
            {
                output.WriteLine(goal.SaveString());
            }
        }
    }

    static void LoadGoals()
    {
        Console.Write("Filename: ");
        string filename = Console.ReadLine();

        goals.Clear();

        string[] lines = File.ReadAllLines(filename);

        score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            if (parts[0] == "SimpleGoal")
            {
                goals.Add(
                    new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        bool.Parse(parts[4])));
            }
            else if (parts[0] == "EternalGoal")
            {
                goals.Add(
                    new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])));
            }
            else if (parts[0] == "ChecklistGoal")
            {
                goals.Add(
                    new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        int.Parse(parts[4]),
                        int.Parse(parts[5]),
                        int.Parse(parts[6])));
            }
        }
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }
}