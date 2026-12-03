
class Program
{
    static void Main(string[] args)
    {
        // Creativity Feature: Achievement Badges
        // Players unlock achievement badges by reaching milestones
        // such as recording their first event, earning points,
        // completing goals, and recording eternal goal events.
        // Unlocked badges are saved and loaded with player progress.

        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
