using Boken.AspNetCore.Hosting.Services;
using Microsoft.AspNetCore.Mvc;

namespace Boken.AspNetCore.Hosting.SampleMvc.Controllers;

public class HomeController : Controller
{
    private readonly IAppUrlService _appUrlService;

    public HomeController(IAppUrlService appUrlService)
    {
        _appUrlService = appUrlService;
    }

    public IActionResult Index()
    {
        ViewBag.PathBase = _appUrlService.GetPathBase();
        ViewBag.PublicBaseUrl = _appUrlService.GetPublicBaseUrl();
        ViewBag.AbsoluteCssUrl = _appUrlService.ToAbsoluteUrl("/css/site.css");
        ViewBag.RequestPathBase = HttpContext.Request.PathBase.ToString();
        ViewBag.RequestPath = HttpContext.Request.Path.ToString();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}