using Microsoft.Extensions.Logging;
using Xunit;

namespace GalleryServer.Web.Pages;

public class IndexModelTests
{
    [Fact]
    public void Constructor_CreatesInstanceWithEmptyMessage()
    {
        var logger = new TestLogger<IndexModel>();

        var model = new IndexModel(logger);

        Assert.NotNull(model);
        Assert.Equal(string.Empty, model.Message);
    }

    [Fact]
    public void OnGet_SetsExpectedMessage()
    {
        var logger = new TestLogger<IndexModel>();
        var model = new IndexModel(logger);

        model.OnGet();

        Assert.Equal("This ASP.NET Core Razor Pages application is running on .NET 8.", model.Message);
    }

    [Fact]
    public void OnGet_WritesInformationLogEntry()
    {
        var logger = new TestLogger<IndexModel>();
        var model = new IndexModel(logger);

        model.OnGet();

        Assert.True(logger.LoggedMessages.Count > 0);
        Assert.Contains(logger.LoggedMessages, message => message.Contains("Home page requested at"));
    }

    private sealed class TestLogger<T> : ILogger<T>
    {
        public List<string> LoggedMessages { get; } = new();

        public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            LoggedMessages.Add(formatter(state, exception));
        }

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new();
            public void Dispose() { }
        }
    }
}
