using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list to store YouTube Video objects
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Learning C# Classes and Objects", "Code Academy", 600);
        video1.AddComment(new Comment("Alice", "This video cleared up my confusion on classes!"));
        video1.AddComment(new Comment("Bob", "Very clear explanation, thanks for sharing."));
        video1.AddComment(new Comment("Charlie", "Can you make a follow-up on inheritance?"));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Object-Oriented Programming in 10 Minutes", "Tech With Tim", 900);
        video2.AddComment(new Comment("David", "Best OOP tutorial I've watched so far."));
        video2.AddComment(new Comment("Eva", "The explanation of encapsulation was top notch."));
        video2.AddComment(new Comment("Frank", "Subscribed! Keep up the great work."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Top 5 Coding Tips for Beginners", "Dev Ed", 450);
        video3.AddComment(new Comment("Grace", "Tip #4 was an absolute game changer for me."));
        video3.AddComment(new Comment("Hannah", "Short, concise, and straight to the point. Love it."));
        video3.AddComment(new Comment("Ian", "Awesome tutorial! Keep them coming."));
        videos.Add(video3);

        // Iterate through the list of videos and display their details and comments
        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthInSeconds()} seconds");
            Console.WriteLine($"Number of Comments: {video.GetCommentCount()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  - {comment.GetCommenterName()}: \"{comment.GetCommentText()}\"");
            }

            Console.WriteLine(new string('-', 50));
        }
    }
}