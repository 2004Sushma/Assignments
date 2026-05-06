using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1_ass.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string StudentName { get; set; }

        [BindProperty]
        public int StudentId { get; set; }

        public string Message { get; set; }

        public void OnPost()
        {
            Message = "Welcome " + StudentName +
                      " Your ID is " + StudentId;
        }
    }
}