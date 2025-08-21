using Microsoft.AspNetCore.Mvc;

namespace CustomExceptionHandlingEx.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}

		public int GetDivision(int a, int b)
		{
			return a / b;
		}
	}
}
