using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UnitConverter.Models;
using UnitConverter.Interfaces;

namespace UnitConverter.Controllers;


public class LengthController : Controller
{
    private readonly ILogger<LengthController> _logger;
    private readonly IConvert _convert;

    public LengthController(ILogger<LengthController> logger, IConvert convert)
    {
        _convert = convert;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult ConvertLength()
    {
        return View();
    }

    [HttpPost]
    public IActionResult ConvertLength([FromBody] ConvertLengthViewModel model)
    {
        var viewModel = _convert.ConvertLength(model);
        return Json(viewModel);
    }

}
