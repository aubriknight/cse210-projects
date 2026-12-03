using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video(
            "Top 10 Study Tips for College Students",
            "Learning Hub",
             720);

        video1.AddComment(new Comment("Emma", "This will help so much with finals."));
        video1.AddComment(new Comment("Jake", "Currently need to lock in."));
        video1.AddComment(new Comment("Liam", "What about tips for roommates?"));

        Video video2 = new Video(
            "How to Bake Perfect Chocolate Chip Cookies",
            "Kitchen Creations",
            950);

        video2.AddComment(new Comment("Sophia", "Very easy to follow."));
        video2.AddComment(new Comment("Noah", "I was finally able to make something good."));
        video2.AddComment(new Comment("Olivia", "Need a recipe for banana bread, any tips?"));

        Video video3 = new Video(
            "Beginner's Guide to Home Workouts",
            "Fitness Central",
            600);

        video3.AddComment(new Comment("Mason", "Excellent introduction."));
        video3.AddComment(new Comment("Ella", "Thank you!"));
        video3.AddComment(new Comment("Lucas", "Very Useful."));

        Video video4 = new Video(
            "Exploring the World's Most Beautiful National Parks",
            "Travel Adventures",
            1100);

        video4.AddComment(new Comment("Charlotte", "Very beautiful."));
        video4.AddComment(new Comment("Ethan", "Looking forward to more videos."));
        video4.AddComment(new Comment("Amelia", "Subscribed!"));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            Console.WriteLine("Comment List:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"- {comment.GetName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}