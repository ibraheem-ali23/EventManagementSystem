using EventManagementSystem.Data;
using EventManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagementSystem.Services
{
    public class ChatbotService
    {
        private readonly AppDbContext _context;

        // Keywords that indicate user intent categories
        private static readonly string[] GreetingWords = { "hi", "hello", "hey", "greetings", "howdy", "sup", "good morning", "good afternoon", "good evening" };
        private static readonly string[] HelpWords = { "help", "what can you do", "what do you do", "how does this work", "assist", "guide", "support" };
        private static readonly string[] ListEventWords = { "what events", "list events", "show events", "all events", "available events", "upcoming events", "what's on", "whats on" };
        private static readonly string[] RecommendWords = { "recommend", "suggest", "what should i", "for me", "personalize", "based on", "similar", "like" };
        private static readonly string[] TrendingWords = { "trending", "popular", "most popular", "top events", "best events", "hot", "what's trending", "whats trending" };
        private static readonly string[] RegisteredWords = { "my events", "registered", "signed up", "attending", "my registrations", "booked" };
        private static readonly string[] ThankWords = { "thanks", "thank you", "thx", "ty", "appreciate", "great", "awesome", "perfect", "wonderful" };
        private static readonly string[] ByeWords = { "bye", "goodbye", "see you", "later", "cya", "farewell" };
        private static readonly string[] AboutWords = { "what is this", "about", "what is eventms", "what is this app", "tell me about" };

        public ChatbotService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ChatbotResponse> GetResponseAsync(int? userId, string userMessage)
        {
            var msg = userMessage.Trim().ToLower();

            // --- Intent Detection ---
            if (MatchesAny(msg, GreetingWords))
                return Greeting(userId.HasValue && userId > 0);

            if (MatchesAny(msg, ThankWords))
                return Thanks();

            if (MatchesAny(msg, ByeWords))
                return Bye();

            if (MatchesAny(msg, AboutWords))
                return About();

            if (MatchesAny(msg, HelpWords))
                return Help();

            if (MatchesAny(msg, RegisteredWords))
                return await MyEvents(userId);

            if (MatchesAny(msg, ListEventWords))
                return await ListUpcomingEvents();

            if (MatchesAny(msg, TrendingWords))
                return await TrendingEvents();

            if (MatchesAny(msg, RecommendWords))
                return await Recommend(userId);

            // Default: try to recommend, treat as recommendation request
            return await Recommend(userId);
        }

        // ─────────────────────────────────────────────
        //  Intent Handlers
        // ─────────────────────────────────────────────

        private static ChatbotResponse Greeting(bool isLoggedIn)
        {
            if (isLoggedIn)
                return new ChatbotResponse
                {
                    Message = "👋 Hey there! Great to see you! I'm your event recommendation assistant.\n\nI can suggest events based on your history, show you what's trending, or answer questions about upcoming events.\n\nWhat would you like to explore today?",
                    QuickReplies = new[] { "Recommend events 🎯", "What's trending? 🔥", "Show upcoming events 📅" }
                };

            return new ChatbotResponse
            {
                Message = "👋 Hello! I'm the EventMS chatbot. I can help you discover amazing events!\n\nLog in to get personalized recommendations, or I can show you what's trending right now.",
                QuickReplies = new[] { "What's trending? 🔥", "Show upcoming events 📅", "Help ❓" }
            };
        }

        private static ChatbotResponse Thanks() =>
            new ChatbotResponse
            {
                Message = "😊 You're very welcome! Is there anything else I can help you with?",
                QuickReplies = new[] { "Recommend events 🎯", "What's trending? 🔥" }
            };

        private static ChatbotResponse Bye() =>
            new ChatbotResponse
            {
                Message = "👋 Goodbye! Hope to see you at an event soon. Have a great day! 🎉",
                QuickReplies = Array.Empty<string>()
            };

        private static ChatbotResponse About() =>
            new ChatbotResponse
            {
                Message = "🎪 **EventMS** is an Event Management System where you can:\n\n• 📅 Browse upcoming events\n• 🎟️ Register for events you love\n• 📊 Track your event history\n• 🤖 Get personalized recommendations (that's me!)\n\nWhat would you like to do?",
                QuickReplies = new[] { "Recommend events 🎯", "Show upcoming events 📅", "What's trending? 🔥" }
            };

        private static ChatbotResponse Help() =>
            new ChatbotResponse
            {
                Message = "🤖 I'm your smart event assistant! Here's what I can do:\n\n🎯 **Recommend** — Personalized events based on your history\n🔥 **Trending** — Most popular events right now\n📅 **List events** — Show all upcoming events\n📌 **My events** — Your registered events\n\nJust type naturally or tap a suggestion below!",
                QuickReplies = new[] { "Recommend events 🎯", "What's trending? 🔥", "Show upcoming events 📅", "My events 📌" }
            };

        private async Task<ChatbotResponse> MyEvents(int? userId)
        {
            if (!userId.HasValue || userId == 0)
                return new ChatbotResponse
                {
                    Message = "🔒 You need to be logged in to see your registered events. Please sign in first!",
                    QuickReplies = new[] { "What's trending? 🔥", "Show upcoming events 📅" }
                };

            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RegisteredAt)
                .ToListAsync();

            if (!registrations.Any())
                return new ChatbotResponse
                {
                    Message = "📭 You haven't registered for any events yet. Let me suggest some you might enjoy!",
                    QuickReplies = new[] { "Recommend events 🎯", "What's trending? 🔥" }
                };

            var lines = registrations.Select(r =>
                $"• **{r.Event.Title}** — {r.Event.Date:MMM dd, yyyy}");
            var list = string.Join("\n", lines);

            return new ChatbotResponse
            {
                Message = $"📌 Here are your registered events:\n\n{list}\n\nWould you like me to recommend more events similar to these?",
                QuickReplies = new[] { "Recommend events 🎯", "What's trending? 🔥" }
            };
        }

        private async Task<ChatbotResponse> ListUpcomingEvents()
        {
            var events = await _context.Events
                .Where(e => e.Date >= DateTime.Now)
                .OrderBy(e => e.Date)
                .Take(6)
                .ToListAsync();

            if (!events.Any())
                return new ChatbotResponse
                {
                    Message = "😔 There are no upcoming events at the moment. Check back soon — new events are added regularly!",
                    QuickReplies = new[] { "What's trending? 🔥", "Help ❓" }
                };

            var lines = events.Select(e =>
                $"• **{e.Title}** — {e.Date:MMM dd, yyyy} 📍 {e.Location}");
            var list = string.Join("\n", lines);

            return new ChatbotResponse
            {
                Message = $"📅 Here are the upcoming events:\n\n{list}\n\nWant a personalized recommendation based on your interests?",
                QuickReplies = new[] { "Recommend events 🎯", "What's trending? 🔥" }
            };
        }

        private async Task<ChatbotResponse> TrendingEvents()
        {
            var trending = await _context.Events
                .Where(e => e.Date >= DateTime.Now)
                .Include(e => e.Registrations)
                .OrderByDescending(e => e.Registrations.Count)
                .ThenBy(e => e.Date)
                .Take(3)
                .ToListAsync();

            if (!trending.Any())
                return new ChatbotResponse
                {
                    Message = "😔 No upcoming events found right now. Check back soon!",
                    QuickReplies = new[] { "Help ❓" }
                };

            var lines = trending.Select(e =>
                $"🔥 **{e.Title}**\n   📅 {e.Date:MMM dd, yyyy}  |  📍 {e.Location}  |  👥 {e.Registrations.Count} registered");
            var list = string.Join("\n\n", lines);

            return new ChatbotResponse
            {
                Message = $"🔥 Here are the hottest events right now:\n\n{list}\n\nThese are the most popular upcoming events. Want a personalized pick?",
                QuickReplies = new[] { "Recommend events 🎯", "Show upcoming events 📅" }
            };
        }

        private async Task<ChatbotResponse> Recommend(int? userId)
        {
            // If user is logged in and has history → personalized
            if (userId.HasValue && userId > 0)
            {
                var attended = await _context.Registrations
                    .Include(r => r.Event)
                    .Where(r => r.UserId == userId)
                    .Select(r => r.Event)
                    .ToListAsync();

                if (attended.Any())
                    return await PersonalizedRecommend(userId.Value, attended);
            }

            // No history → trending fallback
            return await TrendingFallback();
        }

        private async Task<ChatbotResponse> PersonalizedRecommend(int userId, List<Event> attended)
        {
            // Extract keywords from attended events
            var keywords = ExtractKeywords(attended);

            // Get all upcoming events not already registered
            var registeredIds = attended.Select(e => e.Id).ToHashSet();
            var candidates = await _context.Events
                .Where(e => e.Date >= DateTime.Now && !registeredIds.Contains(e.Id))
                .Include(e => e.Registrations)
                .ToListAsync();

            if (!candidates.Any())
                return new ChatbotResponse
                {
                    Message = "🎉 Wow, you've registered for everything! Keep an eye out for new events — I'll let you know when something great shows up.\n\nFor now, here's what's coming up for you:\n" +
                              string.Join("\n", attended.Where(e => e.Date >= DateTime.Now).Select(e => $"• **{e.Title}** on {e.Date:MMM dd}")),
                    QuickReplies = new[] { "My events 📌", "What's trending? 🔥" }
                };

            // Score candidates
            var scored = candidates
                .Select(e => new { Event = e, Score = ScoreEvent(e, keywords) + e.Registrations.Count * 0.5 })
                .OrderByDescending(x => x.Score)
                .Take(3)
                .ToList();

            // Pick the top attended event for the "because you liked" explanation
            var becauseOf = attended.OrderByDescending(e => e.Date).First();

            var lines = scored.Select(x =>
                $"⭐ **{x.Event.Title}**\n   📅 {x.Event.Date:MMM dd, yyyy}  |  📍 {x.Event.Location}\n   _{(x.Event.Description.Length > 80 ? x.Event.Description[..80] + "..." : x.Event.Description)}_");
            var list = string.Join("\n\n", lines);

            return new ChatbotResponse
            {
                Message = $"🎯 Based on your interest in **\"{becauseOf.Title}\"**, you might love:\n\n{list}\n\nHead to the Events page to register!",
                QuickReplies = new[] { "Show upcoming events 📅", "What's trending? 🔥", "My events 📌" }
            };
        }

        private async Task<ChatbotResponse> TrendingFallback()
        {
            var trending = await _context.Events
                .Where(e => e.Date >= DateTime.Now)
                .Include(e => e.Registrations)
                .OrderByDescending(e => e.Registrations.Count)
                .ThenBy(e => e.Date)
                .Take(3)
                .ToListAsync();

            if (!trending.Any())
                return new ChatbotResponse
                {
                    Message = "😔 No upcoming events at the moment. Please check back soon!",
                    QuickReplies = new[] { "Help ❓" }
                };

            var lines = trending.Select(e =>
                $"⭐ **{e.Title}**\n   📅 {e.Date:MMM dd, yyyy}  |  📍 {e.Location}  |  👥 {e.Registrations.Count} registered");
            var list = string.Join("\n\n", lines);

            return new ChatbotResponse
            {
                Message = $"✨ Since you're new here, here are our most popular upcoming events:\n\n{list}\n\nRegister for an event and I'll give you fully personalized recommendations next time! 🎯",
                QuickReplies = new[] { "What's trending? 🔥", "Show upcoming events 📅", "Help ❓" }
            };
        }

        // ─────────────────────────────────────────────
        //  Helpers
        // ─────────────────────────────────────────────

        private static bool MatchesAny(string message, string[] words) =>
            words.Any(w => message.Contains(w));

        private static HashSet<string> ExtractKeywords(IEnumerable<Event> events)
        {
            // Stop words to ignore
            var stopWords = new HashSet<string> { "a", "an", "the", "and", "or", "but", "in", "on", "at", "to", "for",
                "of", "with", "is", "are", "was", "were", "be", "been", "being", "have", "has", "had",
                "do", "does", "did", "will", "would", "could", "should", "may", "might", "shall",
                "this", "that", "these", "those", "it", "its", "from", "by", "as", "up", "into",
                "through", "during", "including", "how", "your", "our", "their", "you", "we" };

            var keywords = new HashSet<string>();
            foreach (var ev in events)
            {
                var words = (ev.Title + " " + ev.Description)
                    .ToLower()
                    .Split(new[] { ' ', ',', '.', '!', '?', ':', ';', '-', '(', ')', '\n', '\r' },
                           StringSplitOptions.RemoveEmptyEntries)
                    .Where(w => w.Length > 3 && !stopWords.Contains(w));
                foreach (var w in words)
                    keywords.Add(w);
            }
            return keywords;
        }

        private static double ScoreEvent(Event ev, HashSet<string> keywords)
        {
            var text = (ev.Title + " " + ev.Description).ToLower();
            return keywords.Count(kw => text.Contains(kw));
        }
    }

    public class ChatbotResponse
    {
        public string Message { get; set; } = string.Empty;
        public string[] QuickReplies { get; set; } = Array.Empty<string>();
    }
}
