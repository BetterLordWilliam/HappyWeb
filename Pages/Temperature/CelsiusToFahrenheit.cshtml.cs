using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Happy_Web.Pages.Temperature
{
    public class CelsiusToFahrenheitModel : PageModel
    {
        public void OnGet()
        {
        }

        public void OnPost()
        {
            var itemp = Convert.ToDouble(Request.Form["itemp"]);
            var rtemp = (itemp * 1.8) + 32;
            ViewData["rtemp"] = rtemp;
        }
    }
}
