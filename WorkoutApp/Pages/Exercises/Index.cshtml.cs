using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WorkoutApp.Data;
using WorkoutApp.Models;

namespace WorkoutApp.Pages.Exercises
{
    public class IndexModel : PageModel
    {
        private readonly WorkoutApp.Data.WorkoutContext _context;

        public IndexModel(WorkoutApp.Data.WorkoutContext context)
        {
            _context = context;
        }

        public IList<Exercise> Exercise { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Exercise = await _context.Exercise.ToListAsync();
        }
    }
}
