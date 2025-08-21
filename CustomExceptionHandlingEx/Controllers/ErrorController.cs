using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CustomExceptionHandlingEx.Controllers
{
	public class ErrorController : Controller
	{
		public IActionResult Index()
		{
			var exinfo = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

			ViewBag.Message = exinfo.Error.Message;
			ViewBag.Statck = exinfo.Error.StackTrace;
			ViewBag.FilePath = exinfo.Path;
			return View();
		}
	}
}
