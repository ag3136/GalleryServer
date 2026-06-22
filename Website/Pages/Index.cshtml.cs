using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace GalleryServer.Web.Pages;

public sealed class IndexModel(ILogger<IndexModel> logger) : PageModel
{
    public string Message { get; private set; } = string.Empty;

    public void OnGet()
    {
        Message = "This ASP.NET Core Razor Pages application is running on .NET 8.";
        logger.LogInformation("Home page requested at {UtcNow}", DateTime.UtcNow);
    }
}
