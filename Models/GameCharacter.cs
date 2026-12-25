namespace WebBanAcc.Models
{
    public class GameCharacter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; } // Main character image
        public string IconUrl { get; set; } // Small icon for lists
        public int Rarity { get; set; } // 4 or 5
        public string Element { get; set; } // Physical, Fire, Ice, etc.
        public string Path { get; set; } // Hunt, Destruction, etc.
        
        public int TierId { get; set; }
        public Tier Tier { get; set; }

        // Store team suggestions as JSON for flexibility
        public string SuggestedTeamsJson { get; set; } 
        // Example: { "Teammates": [...], "Teams": [...] }
    }
}
