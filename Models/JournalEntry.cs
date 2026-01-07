using SQLite;
using System.ComponentModel.DataAnnotations;

namespace journalapp.Models
{
    public class JournalEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        [Unique]
        public DateTime Date { get; set; }  // Using DateTime for SQLite compatibility, time component ignored for uniqueness

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public MoodType PrimaryMood { get; set; }
        
        // Stored as a comma-separated string of MoodType names
        public string SecondaryMoodsSerialized { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        // Tags stored as a comma-separated string
        public string Tags { get; set; } = string.Empty;

        [Ignore]
        public List<MoodType> SecondaryMoods
        {
            get
            {
                if (string.IsNullOrEmpty(SecondaryMoodsSerialized))
                    return new List<MoodType>();

                return SecondaryMoodsSerialized.Split(',')
                    .Select(Enum.Parse<MoodType>)
                    .ToList();
            }
            set
            {
                if (value == null || !value.Any())
                    SecondaryMoodsSerialized = string.Empty;
                else
                    SecondaryMoodsSerialized = string.Join(",", value);
            }
        }
    }
}
