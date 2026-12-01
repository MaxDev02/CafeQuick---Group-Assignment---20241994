using System.Diagnostics;
namespace CafeQuick.Middleware;
public class RequestTimingMiddleware(RequestDelegate next,ILogger<RequestTimingMiddleware> log) {
 public async Task InvokeAsync(HttpContext context) {
 var timer=Stopwatch.StartNew();
 try { await next(context); }
 finally { log.LogInformation("{Method} {Path} returned {Status} in {Elapsed} ms",context.Request.Method,context.Request.Path,context.Response.StatusCode,timer.Elapsed.TotalMilliseconds); }
 }
}
