using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SmartHouseApi.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? TypeIcon { get; set; } // living, kitchen, bathroom и т.д.

        public string? CustomIconPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public User? User { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
