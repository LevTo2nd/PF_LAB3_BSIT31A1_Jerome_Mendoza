using System.ComponentModel.DataAnnotations;

namespace PF_LAB3_BSIT31A1_Jerome_Mendoza.Models
{
    public class Card
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Rarity { get; set; } = string.Empty;

        [Display(Name = "Character Image")]
        public string? ImageUrl { get; set; }

        // Add more properties if you want (e.g., Description, PowerLevel, etc.)
    }
}
