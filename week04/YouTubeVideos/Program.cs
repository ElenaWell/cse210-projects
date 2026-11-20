using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the YouTubeVideos Project.");

        // Create videos
        Video video1 = new Video("The Beauty of Nature", "Elena", 420);
        Video video2 = new Video("Learning C#", "Code Academy", 600);
        Video video3 = new Video("A Day in Japan", "Travel Diaries", 850);

        // Add comments to video 1
        video1.AddComment(new Comment("Alex", "Beautiful scenery!"));
        video1.AddComment(new Comment("Mia", "I love nature videos."));
        video1.AddComment(new Comment("James", "Very relaxing."));

        // Add comments to video 2
        video2.AddComment(new Comment("Sophie", "This helped me understand C#!"));
        video2.AddComment(new Comment("Daniel", "Great explanation."));
        video2.AddComment(new Comment("Chris", "Looking forward to more lessons."));

        // Add comments to video 3
        video3.AddComment(new Comment("Anna", "Japan looks amazing!"));
        video3.AddComment(new Comment("Lucas", "I want to visit someday."));
        video3.AddComment(new Comment("Emma", "Beautiful places!"));

        // Store videos in a list
        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3
        };

        // Display video information and comments
        foreach (Video video in videos)
        {
            Console.WriteLine($"\nTitle: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Number of Comments: {video.GetCommentCount()}");

            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.GetCommenterName()}: {comment.GetText()}");
            }

            Console.WriteLine("------------------------------");
        }
    }
}