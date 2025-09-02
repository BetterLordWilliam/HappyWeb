using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Happy_Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    public string[]? Things { get; set; }
    public string? EpicThing { get; set; }

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        Things = [ "Will Otterbein", "This is another string", "This is the Best string" ];
        EpicThing = "This is a really epic string";
    }
}
