using Microsoft.AspNetCore.Mvc;

namespace Smart.AI.Assisstant.Controllers
{
    public class ChatController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
