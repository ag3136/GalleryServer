using Microsoft.AspNetCore.Http;
using Xunit;

namespace GalleryServer.Web.Pages;

public class ErrorModelTests
{
    [Fact]
    public void Constructor_InitializesWithNullRequestId()
    {
        var model = new ErrorModel();

        Assert.Null(model.RequestId);
    }

    [Fact]
    public void OnGet_SetsRequestIdFromHttpContextTraceIdentifier()
    {
        var model = new ErrorModel();
        var httpContext = new DefaultHttpContext();
        httpContext.TraceIdentifier = "trace-123";
        model.PageContext.HttpContext = httpContext;

        model.OnGet();

        Assert.Equal("trace-123", model.RequestId);
    }

    [Fact]
    public void OnGet_WhenTraceIdentifierIsEmpty_SetsEmptyRequestId()
    {
        var model = new ErrorModel();
        var httpContext = new DefaultHttpContext();
        httpContext.TraceIdentifier = string.Empty;
        model.PageContext.HttpContext = httpContext;

        model.OnGet();

        Assert.Equal(string.Empty, model.RequestId);
    }
}
