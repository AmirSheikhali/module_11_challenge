using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class TasksModel : PageModel
{
    // This connects form inputs to C#
    [BindProperty]
    public TaskInputModel Task { get; set; }

    // This is your validation model
    public class TaskInputModel
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5")]
        public int Priority { get; set; }
    }

    public IActionResult OnPost()
    {
        // If validation fails → stay on page
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Fake "save"
        TempData["Message"] = "Task added successfully!";

        return RedirectToPage();
    }
}