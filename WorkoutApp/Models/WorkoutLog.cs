using System;
using System.ComponentModel.DataAnnotations;

namespace WorkoutApp.Models
{
    public class WorkoutLog
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        [Display(Name = "User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Display(Name = "Exercise")]
        public int ExerciseId { get; set; }
        public Exercise? Exercise { get; set; }

        public int Duration { get; set; }
    }
}