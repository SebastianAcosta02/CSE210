// Eternal Quest Program
//
// Exceeding requirements:
// - Leveling system: every 1000 points the user levels up and earns a new
//   title (Beginner, Apprentice, Adventurer, Hero, Champion, Legend).
//   The current level, title, and progress to the next level show above the menu,
//   and a "LEVEL UP!" message appears when the user reaches a new level.
// - Input checking: the program asks again if the user types something that is
//   not a number, and it won't crash on an invalid goal number or a missing save file.
// - Recording a goal that is already complete gives a message instead of extra points.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
