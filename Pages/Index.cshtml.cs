using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementSystem.models;
using System.Collections.Generic;

namespace StudentManagementSystem.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public Student Student { get; set; } = new Student();

        // Ye line sabse important hai-iske bina error ayega
        public List<Student> Students { get; set; } = new List<Student>();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Student != null)
            {
                Student.Id = Students.Count + 1; //Auto ID
                Students.Add(Student);
                Student = new Student(); // Form clear krny k liye
            }
            return Page();
        }
    }
}
