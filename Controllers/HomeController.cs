using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MongoDb.Models;
using MongoDb.Services;

namespace MongoDb.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IRestaurantService _restaurantService;
    private readonly IReservationService _reservationService;

    public HomeController(ILogger<HomeController> logger, IRestaurantService restaurantService, IReservationService reservationService)
    {
        _logger = logger;
        _restaurantService = restaurantService;
        _reservationService = reservationService;
    }

    public IActionResult Index()
    {
        var restaurants = _restaurantService.GetAllRestaurants();
        var reservations = _reservationService.GetAllReservations();
        return View((restaurants, reservations));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
