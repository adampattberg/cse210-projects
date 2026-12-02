using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Unboxing the TrailBlazer Backpack", "Maya Outdoors", 612);
        video1.AddComment(new Comment("Jordan", "Great review! The zipper close-up was really helpful."));
        video1.AddComment(new Comment("Priya", "I've been looking for a pack like this for hiking."));
        video1.AddComment(new Comment("Sam", "Does it fit a 15-inch laptop?"));
        videos.Add(video1);

        Video video2 = new Video("Best Camping Stoves of the Year", "Camp Kitchen Co.", 845);
        video2.AddComment(new Comment("Lee", "The SummitFlame stove at 4:30 looks amazing."));
        video2.AddComment(new Comment("Carla", "Thanks for including the price comparison."));
        video2.AddComment(new Comment("Devon", "Would love to see a wind test next time."));
        video2.AddComment(new Comment("Mina", "Subscribed!"));
        videos.Add(video2);

        Video video3 = new Video("Morning Routine With My New Water Bottle", "Daily Habits with Ana", 327);
        video3.AddComment(new Comment("Tom", "Is that the AquaPure brand?"));
        video3.AddComment(new Comment("Riley", "Love the color!"));
        video3.AddComment(new Comment("Ana", "Yes, it's the AquaPure 32 oz."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthSeconds()} seconds");
            Console.WriteLine($"Number of comments: {video.GetNumberOfComments()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  {comment.GetName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}
