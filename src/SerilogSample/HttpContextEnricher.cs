using Serilog.Core;
using Serilog.Events;

namespace SerilogSample;

public class HttpContextEnricher(IHttpContextAccessor httpContextAccessor) : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var httpContext = httpContextAccessor.HttpContext;

        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("LevelNumber", (int)logEvent.Level));
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("IsHttp", httpContext is not null));

        if (httpContext is not null)
        {
            //var userName = httpContext.User.Identity?.Name;

            var userName = "edoardo.inamo@example.com";

            if (!string.IsNullOrEmpty(userName))
            {
                var userNameProperty = propertyFactory.CreateProperty("UserName", userName);
                logEvent.AddPropertyIfAbsent(userNameProperty);
            }
        }
    }
}
