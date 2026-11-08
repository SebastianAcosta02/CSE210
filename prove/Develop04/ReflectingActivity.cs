using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>();
    private List<string> _questions = new List<string>();

    // keeps track of questions that haven't been asked yet this session
    private List<string> _unusedQuestions = new List<string>();

    private Random _random = new Random();

    public ReflectingActivity()
        : base("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _prompts.Add("Think of a time when you stood up for someone else.");
        _prompts.Add("Think of a time when you did something really difficult.");
        _prompts.Add("Think of a time when you helped someone in need.");
        _prompts.Add("Think of a time when you did something truly selfless.");

        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("Have you ever done anything like this before?");
        _questions.Add("How did you get started?");
        _questions.Add("How did you feel when it was complete?");
        _questions.Add("What made this time different than other times when you were not as successful?");
        _questions.Add("What is your favorite thing about this experience?");
        _questions.Add("What could you learn from this experience that applies to other situations?");
        _questions.Add("What did you learn about yourself through this experience?");
        _questions.Add("How can you keep this experience in mind in the future?");
    }

    public void Run()
    {
        DisplayStartingMessage();

        DisplayPrompt();

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.Clear();

        int secondsLeft = GetDuration();

        while (secondsLeft > 0)
        {
            int pauseSeconds = 10;
            if (secondsLeft < pauseSeconds)
            {
                pauseSeconds = secondsLeft;
            }

            DisplayQuestions(pauseSeconds);
            secondsLeft -= pauseSeconds;
        }

        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }

    // doesn't repeat a question until all of them have been used
    public string GetRandomQuestion()
    {
        if (_unusedQuestions.Count == 0)
        {
            foreach (string question in _questions)
            {
                _unusedQuestions.Add(question);
            }
        }

        int index = _random.Next(_unusedQuestions.Count);
        string chosen = _unusedQuestions[index];
        _unusedQuestions.RemoveAt(index);
        return chosen;
    }

    public void DisplayPrompt()
    {
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine(" --- " + GetRandomPrompt() + " ---");
        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press enter to continue.");
        Console.ReadLine();
    }

    public void DisplayQuestions(int seconds)
    {
        Console.Write("> " + GetRandomQuestion() + " ");
        ShowSpinner(seconds);
        Console.WriteLine();
    }
}
