using EventManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagementSystem.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Ensure database is created and migrated
            await context.Database.MigrateAsync();

            // Seed sample events if none exist
            if (!await context.Events.AnyAsync())
            {
                var events = new List<Event>
                {
                    new Event
                    {
                        Title = "Tech Conference 2025",
                        Description = "A full-day conference covering the latest trends in software development, AI, and cloud computing. Join industry experts for insightful talks and networking opportunities.",
                        Date = DateTime.Now.AddDays(15),
                        Location = "Grand Convention Center, Hall A"
                    },
                    new Event
                    {
                        Title = "Web Development Workshop",
                        Description = "Hands-on workshop covering ASP.NET Core, React, and modern web development best practices. Suitable for intermediate developers looking to level up their skills.",
                        Date = DateTime.Now.AddDays(7),
                        Location = "Tech Hub, Room 201"
                    },
                    new Event
                    {
                        Title = "Startup Networking Night",
                        Description = "Connect with entrepreneurs, investors, and innovators in a relaxed networking environment. Share ideas, find co-founders, or discover your next investment opportunity.",
                        Date = DateTime.Now.AddDays(30),
                        Location = "Innovation Space, Downtown"
                    },
                    new Event
                    {
                        Title = "Database Design Masterclass",
                        Description = "Deep dive into database design principles, SQL optimization, and Entity Framework Core. Learn how to design scalable and performant data models.",
                        Date = DateTime.Now.AddDays(45),
                        Location = "Online (Zoom)"
                    },
                    new Event
                    {
                        Title = "UI/UX Design Sprint",
                        Description = "A two-day design sprint focused on user experience, prototyping with Figma, and usability testing. Bring your project ideas!",
                        Date = DateTime.Now.AddDays(20),
                        Location = "Creative Studio, Floor 3"
                    },
                    new Event
                    {
                        Title = "Past Event: Intro to Cloud",
                        Description = "Introduction to cloud platforms including Azure, AWS, and Google Cloud. This event has already taken place.",
                        Date = DateTime.Now.AddDays(-10),
                        Location = "University Auditorium"
                    }
                };

                context.Events.AddRange(events);
                await context.SaveChangesAsync();
            }

            // Seed a sample user if none exist
            if (!await context.Users.AnyAsync())
            {
                var sampleUser = new User
                {
                    Name = "John Doe",
                    Email = "john@example.com",
                    Password = "123456"
                };
                context.Users.Add(sampleUser);
                await context.SaveChangesAsync();
            }
        }
    }
}
