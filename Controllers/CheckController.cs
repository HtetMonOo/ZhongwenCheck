using Microsoft.AspNetCore.Mvc;
using ZhongwenCheck.Models;
using ZhongwenCheck.Services;

namespace ZhongwenCheck.Controllers
{
    public class CheckController : Controller
    {
        private readonly ICheckService _chineseCheckService;

        public CheckController(ICheckService chineseCheckService)
        {
            _chineseCheckService = chineseCheckService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CheckViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(CheckViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.InputText))
            {
                model.ErrorMessage = "Please enter some Chinese text to check!";
                return View(model);
            }

            model.CheckedResult = await _chineseCheckService.CheckTextAsync(model.InputText);

            return View(model);
        }
    }
}