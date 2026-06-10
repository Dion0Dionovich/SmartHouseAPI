using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SmartHouseApi.Models
{
    public class Device
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Identifier { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string DeviceType { get; set; } = string.Empty; // "light" или "conditioner"

        public bool IsOn { get; set; } = false;

        public int Value1 { get; set; } = 50; // яркость (0-100) или температура (16-30)

        public int Value2 { get; set; } = 0;  // мощность (0-100) для кондиционера

        public string? CustomIconPath { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public Room? Room { get; set; }
    }
}
