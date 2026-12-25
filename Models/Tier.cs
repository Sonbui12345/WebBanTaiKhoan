using System.Collections.Generic;

namespace WebBanAcc.Models
{
    public class Tier
    {
        public int Id { get; set; }
        public string Name { get; set; } // S+, S, A, B, etc.
        public string Color { get; set; } // Hex color for the tier
        public string Description { get; set; }

        public List<GameCharacter> Characters { get; set; } = new List<GameCharacter>();
    }
}
