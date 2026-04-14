using System.ComponentModel.DataAnnotations;

namespace WorkoutApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
    }
}