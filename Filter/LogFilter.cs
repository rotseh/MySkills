using System.Linq;
using Microsoft.AspNetCore.Mvc.Filters;
using NLog;

namespace MySkills.Filter
{
    public class LogFilter : IActionFilter
    {
        private static readonly Logger _execLogger = LogManager.GetLogger("ExecutionLogger");

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var methodName = context.ActionDescriptor.DisplayName;

            var parameters = string.Join(", ",context.ActionArguments.Select(kv => $"{kv.Key}={kv.Value}"));

            _execLogger.Info("{@Method}|{@Parameters}", methodName, parameters);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}