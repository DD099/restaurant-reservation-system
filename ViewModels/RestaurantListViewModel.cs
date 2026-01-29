using System;
using MongoDb.Models;

namespace MongoDb.ViewModels;

public class RestaurantViewModel
{
    public IEnumerable<Restaurant>? Restaurants { get; set; }
}
