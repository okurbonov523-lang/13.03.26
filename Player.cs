using System;

namespace day_1;

class Player
{
    public string Name;
    public int Number;
    public string Position;
    public string Team;

    public Player(string name, int number, string position, string team)
    {
        Name = name;
        Number = number;
        Position = position;
        Team = team;
    }

    public void ScoreGoal()
    {
        Console.WriteLine(Name + " scores a goal!");
    }

    public void AssistGoal(string playerName)
    {
        Console.WriteLine(Name + " assists a goal for " + playerName + ".");
    }

    public string GetInfo()
    {
        return "Name: " + Name + "\nNumber: " + Number + "\nPosition: " + Position + "\nTeam: " + Team;
    }
}