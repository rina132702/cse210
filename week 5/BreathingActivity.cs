
using System;
using System.Diagnostics;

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

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            int remaining = (int)Math.Ceiling(
                GetDuration() - timer.Elapsed.TotalSeconds
            );

            if (remaining <= 0)
            {
                break;
            }

            Console.Write("\nBreathe in... ");
            ShowCountDown(Math.Min(4, remaining));

            remaining = (int)Math.Ceiling(
                GetDuration() - timer.Elapsed.TotalSeconds
            );

            if (remaining <= 0)
            {
                break;
            }

            Console.Write("\nBreathe out... ");
            ShowCountDown(Math.Min(6, remaining));

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
