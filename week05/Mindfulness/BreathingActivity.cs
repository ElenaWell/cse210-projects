
using System;
using System.Threading;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int duration = GetDuration();
        int elapsed = 0;
        int breathDuration = 5;

        while (elapsed < duration)
        {
            Console.WriteLine();
            Console.WriteLine("Breathe in...");
            int currentDuration = Math.Min(breathDuration, duration - elapsed);
            ShowCountDown(currentDuration);
            elapsed += currentDuration;

            if (elapsed >= duration)
                break;

            Console.WriteLine();
            Console.WriteLine("Breathe out...");
            currentDuration = Math.Min(breathDuration, duration - elapsed);
            ShowCountDown(currentDuration);
            elapsed += currentDuration;
        }

        DisplayEndingMessage();
    }
}
