using System;
using MongoDb.Models;

namespace MongoDb.ViewModels;

public class RestaurantListViewModel
{
    public IEnumerable<Restaurant>? Restaurants { get; set; }
}
