using journalapp.Models;

namespace journalapp.Services
{
    public class JournalService
    {
        private readonly DatabaseService _dbService;

        public JournalService(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public async Task<JournalEntry?> GetEntryByDateAsync(DateTime date)
        {
            var db = await _dbService.GetConnectionAsync();
            // SQLite ignores time in comparison if stored as ticks/ISO string usually, but let's be safe and query ranges or simple equality if dates are normalized
            // Since we store DateTime, let's just make sure we save with 00:00:00 time component always.
            var start = date.Date;
            var end = start.AddDays(1);
            
            // We'll search for exact match on Date property assuming it's normalized to midnight
            return await db.Table<JournalEntry>()
                           .Where(e => e.Date == start)
                           .FirstOrDefaultAsync();
        }

        public async Task<JournalEntry> GetOrCreateEntryForDateAsync(DateTime date)
        {
            var entry = await GetEntryByDateAsync(date);
            if (entry == null)
            {
                entry = new JournalEntry
                {
                    Date = date.Date,
                    Title = "",
                    Content = "",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
            }
            return entry;
        }

        public async Task SaveEntryAsync(JournalEntry entry)
        {
            var db = await _dbService.GetConnectionAsync();
            entry.UpdatedAt = DateTime.Now;
            if (entry.Id == 0)
            {
                entry.CreatedAt = DateTime.Now; // Ensure created at is set
                await db.InsertAsync(entry);
            }
            else
            {
                await db.UpdateAsync(entry);
            }
        }

        public async Task DeleteEntryAsync(JournalEntry entry)
        {
            var db = await _dbService.GetConnectionAsync();
            await db.DeleteAsync(entry);
        }

        public async Task<List<JournalEntry>> GetEntriesAsync(string? searchTerm = null, DateTime? from = null, DateTime? to = null, MoodType? mood = null, string? tag = null, int? page = null, int pageSize = 10)
        {
            var db = await _dbService.GetConnectionAsync();
            var query = db.Table<JournalEntry>();

            if (from.HasValue)
                query = query.Where(e => e.Date >= from.Value);
            
            if (to.HasValue)
                query = query.Where(e => e.Date <= to.Value);

             if (mood.HasValue)
                query = query.Where(e => e.PrimaryMood == mood.Value);

            var list = await query.ToListAsync();

            // Client-side filtering for complex types
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lower = searchTerm.ToLower();
                list = list.Where(e => (e.Title?.ToLower().Contains(lower) ?? false) || (e.Content?.ToLower().Contains(lower) ?? false)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                var lowerTag = tag.ToLower();
                list = list.Where(e => e.Tags.ToLower().Contains(lowerTag)).ToList();
            }

            list = list.OrderByDescending(e => e.Date).ToList();

            if (page.HasValue)
            {
                list = list.Skip((page.Value - 1) * pageSize).Take(pageSize).ToList();
            }

            return list;
        }

        public async Task<int> GetTotalEntriesCountAsync(string? searchTerm = null, MoodType? mood = null, string? tag = null)
        {
             var entries = await GetEntriesAsync(searchTerm, null, null, mood, tag);
             return entries.Count;
        }

        // Analytics
        public async Task<int> GetCurrentStreakAsync()
        {
            var db = await _dbService.GetConnectionAsync();
            var entries = await db.Table<JournalEntry>().OrderByDescending(e => e.Date).ToListAsync();
            
            if (!entries.Any()) return 0;

            int streak = 0;
            var today = DateTime.Today;
            var dates = entries.Select(e => e.Date.Date).ToHashSet();
            
            var current = today;
            if (!dates.Contains(current)) current = today.AddDays(-1);
            if (!dates.Contains(current)) return 0; 

            while (dates.Contains(current))
            {
                streak++;
                current = current.AddDays(-1);
            }
            return streak;
        }

        public async Task<int> GetLongestStreakAsync()
        {
            var db = await _dbService.GetConnectionAsync();
            var entries = await db.Table<JournalEntry>().OrderBy(e => e.Date).ToListAsync();
            
            if (!entries.Any()) return 0;

            int longestStreak = 0;
            int currentStreak = 0;
            DateTime? lastDate = null;

            foreach (var entry in entries)
            {
                var date = entry.Date.Date;
                if (lastDate == null || date == lastDate.Value.AddDays(1))
                {
                    currentStreak++;
                }
                else if (date != lastDate.Value) // Skip same day if any
                {
                    currentStreak = 1;
                }
                
                if (currentStreak > longestStreak) longestStreak = currentStreak;
                lastDate = date;
            }

            return longestStreak;
        }

        public async Task<int> GetMissedDaysAsync()
        {
            var db = await _dbService.GetConnectionAsync();
            var entries = await db.Table<JournalEntry>().OrderBy(e => e.Date).ToListAsync();
            
            if (!entries.Any()) return 0;

            var firstDate = entries.First().Date.Date;
            var lastDate = DateTime.Today;
            int totalDays = (lastDate - firstDate).Days + 1;
            int recordedDays = entries.Select(e => e.Date.Date).Distinct().Count();

            return Math.Max(0, totalDays - recordedDays);
        }

        public async Task<Dictionary<DateTime, int>> GetWordCountTrendsAsync(int days = 30)
        {
            var db = await _dbService.GetConnectionAsync();
            var startDate = DateTime.Today.AddDays(-days);
            var entries = await db.Table<JournalEntry>().Where(e => e.Date >= startDate).ToListAsync();
            
            var trends = new Dictionary<DateTime, int>();
            for (int i = 0; i <= days; i++)
            {
                var date = startDate.AddDays(i);
                var entry = entries.FirstOrDefault(e => e.Date.Date == date);
                int count = entry?.Content?.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length ?? 0;
                trends[date] = count;
            }
            return trends;
        }

        public async Task<Dictionary<MoodType, int>> GetMoodDistributionAsync()
        {
            var db = await _dbService.GetConnectionAsync();
            var entries = await db.Table<JournalEntry>().ToListAsync();

            return entries.GroupBy(e => e.PrimaryMood)
                          .ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<Dictionary<string, int>> GetTopTagsAsync()
        {
            var db = await _dbService.GetConnectionAsync();
            var entries = await db.Table<JournalEntry>().ToListAsync();
            
            var tagCounts = new Dictionary<string, int>();
            foreach (var e in entries)
            {
                if (string.IsNullOrWhiteSpace(e.Tags)) continue;
                var tags = e.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim());
                foreach (var t in tags)
                {
                    if (tagCounts.ContainsKey(t)) tagCounts[t]++;
                    else tagCounts[t] = 1;
                }
            }
            return tagCounts.OrderByDescending(x => x.Value).Take(5).ToDictionary(x => x.Key, x => x.Value);
        }
    }
}
