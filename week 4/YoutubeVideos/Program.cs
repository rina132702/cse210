using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video(
            "Introduction to Medical Coding",
            "Medical Coding Academy", 600);

        video1.AddComment(new Comment("Sarah", "This was very helpful!"));
        video1.AddComment(new Comment("James", "Great explanation of ICD-10 codes."));
        video1.AddComment(new Comment("Emily", "I am excited to learn more."));

        Video video2 = new Video(
            "Learning C# for Beginners",
            "Code Academy", 900);

        video2.AddComment(new Comment("Michael", "This made programming easier."));
        video2.AddComment(new Comment("Jessica", "Great examples!"));
        video2.AddComment(new Comment("Daniel", "I finally understand classes."));

        Video video3 = new Video(
            "Easy Homemade Cinnamon Bites",
            "Home Cooking", 480);

        video3.AddComment(new Comment("Ashley", "These look delicious!"));
        video3.AddComment(new Comment("David", "My family loved this recipe."));
        video3.AddComment(new Comment("Rachel", "Thank you for sharing!"));

        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        Console.WriteLine("YouTube Video Tracker");
        Console.WriteLine("=====================");

        foreach (Video video in videos)
        {
            Console.WriteLine();
            Console.WriteLine($"Title: {video._title}");
            Console.WriteLine($"Author: {video._author}");
            Console.WriteLine($"Length: {video._length} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video._comments)
            {
                Console.WriteLine($"- {comment._name}: {comment._text}");
            }

            Console.WriteLine("-----------------------------");
        }
    }
}
