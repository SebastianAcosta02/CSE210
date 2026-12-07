using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("How to Change a Tire", "DIY Garage", 420);
        video1.AddComment(new Comment("Jake", "This saved me on the side of the road."));
        video1.AddComment(new Comment("Maria", "Clear and easy to follow."));
        video1.AddComment(new Comment("Tom", "What size wrench do you need?"));
        videos.Add(video1);

        Video video2 = new Video("Beginner Beat Making", "Studio Sessions", 615);
        video2.AddComment(new Comment("Chris", "The drum pattern part helped a lot."));
        video2.AddComment(new Comment("Ana", "Can you do one on mixing next?"));
        video2.AddComment(new Comment("Leo", "Made my first beat after this."));
        videos.Add(video2);

        Video video3 = new Video("C# Classes in 10 Minutes", "Code With Sam", 598);
        video3.AddComment(new Comment("Emily", "Finally understand constructors."));
        video3.AddComment(new Comment("Ryan", "Good examples."));
        video3.AddComment(new Comment("Josh", "Wish I found this before my test."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}
