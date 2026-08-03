using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusBuzz.Models
{
    public class Event
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string EventTitle { get; set; }= string.Empty;
        [Required]
        public string EventLocation { get; set; } = string.Empty;
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal EventPrice { get; set; }
}
}
