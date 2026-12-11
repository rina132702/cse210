
using System;

class Program
{
    // EXCEEDING REQUIREMENTS:
    //
    // I implemented a gamification system that allows users
    // to level up for every 500 points earned.
    //
    // Users receive achievement titles based on their level
    // and earn badges when reaching specific point milestones.
    //
    // I added a visual progress bar that displays progress
    // toward the next level, along with a summary of the
    // total number of goals and completed goals.
    //
    // The program displays a special celebration when users
    // level up and prevents completed goals from awarding
    // additional points.
    //
    // I also added input validation and error handling for
    // saving and loading goals to improve program reliability.

    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        manager.Start();
    }
}
