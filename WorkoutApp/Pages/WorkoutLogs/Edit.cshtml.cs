using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkoutApp.Data;
using WorkoutApp.Models;

namespace WorkoutApp.Pages.WorkoutLogs
{
    public class EditModel : PageModel
    {
        private readonly WorkoutApp.Data.WorkoutContext _context;

        public EditModel(WorkoutApp.Data.WorkoutContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WorkoutLog WorkoutLog { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var workoutlog = await _context.WorkoutLog.FirstOrDefaultAsync(m => m.Id == id);
            if (workoutlog == null)
            {
                return NotFound();
            }

            WorkoutLog = workoutlog;
            ViewData["UserId"] = new SelectList(_context.User, "Id", "Name");
            ViewData["ExerciseId"] = new SelectList(_context.Exercise, "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["UserId"] = new SelectList(_context.User, "Id", "Name");
                ViewData["ExerciseId"] = new SelectList(_context.Exercise, "Id", "Name");
                return Page();
            }

            _context.Attach(WorkoutLog).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkoutLogExists(WorkoutLog.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool WorkoutLogExists(int id)
        {
            return _context.WorkoutLog.Any(e => e.Id == id);
        }
    }
}
