using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int secondsLeft = GetDuration();

        while (secondsLeft > 0)
        {
            int breatheInSeconds = 4;
            if (secondsLeft < breatheInSeconds)
            {
                breatheInSeconds = secondsLeft;
            }

            Console.WriteLine();
            Console.Write("Breathe in...");
            ShowCountDown(breatheInSeconds);
            secondsLeft -= breatheInSeconds;
            Console.WriteLine();

            if (secondsLeft == 0)
            {
                break;
            }

            int breatheOutSeconds = 6;
            if (secondsLeft < breatheOutSeconds)
            {
                breatheOutSeconds = secondsLeft;
            }

            Console.Write("Now breathe out...");
            ShowCountDown(breatheOutSeconds);
            secondsLeft -= breatheOutSeconds;
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
