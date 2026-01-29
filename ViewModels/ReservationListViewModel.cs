using System;
using MongoDb.Models;

namespace MongoDb.ViewModels;

public class ReservationListViewModel
{
    public IEnumerable<Reservation>? Reservations { get; set; }
}
