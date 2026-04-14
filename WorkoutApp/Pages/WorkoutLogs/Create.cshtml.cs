using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WorkoutApp.Data;
using WorkoutApp.Models;

namespace WorkoutApp.Pages.WorkoutLogs
{
    public class CreateModel : PageModel
    {
        private readonly WorkoutApp.Data.WorkoutContext _context;

        public CreateModel(WorkoutApp.Data.WorkoutContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["UserId"] = new SelectList(_context.User, "Id", "Name");
            ViewData["ExerciseId"] = new SelectList(_context.Exercise, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public WorkoutLog WorkoutLog { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["UserId"] = new SelectList(_context.User, "Id", "Name");
                ViewData["ExerciseId"] = new SelectList(_context.Exercise, "Id", "Name");
                return Page();
            }

            _context.WorkoutLog.Add(WorkoutLog);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}