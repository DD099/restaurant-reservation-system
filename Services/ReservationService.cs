using System;
using Microsoft.EntityFrameworkCore;
using MongoDb.Models;
using MongoDB.Bson;

namespace MongoDb.Services;

public class ReservationService : IReservationService
{
    private readonly RestaurantReservationDBContext _restaurantDbContext;
    public ReservationService(RestaurantReservationDBContext restaurantDbContext)
    {
        _restaurantDbContext = restaurantDbContext;
    }
    public void AddReservation(Reservation reservation)
    {
        _restaurantDbContext.Reservations.Add(reservation);
        _restaurantDbContext.ChangeTracker.DetectChanges();
        Console.WriteLine(_restaurantDbContext.ChangeTracker.DebugView.LongView);
        _restaurantDbContext.SaveChanges();
    }

    public void DeleteReservation(Reservation reservation)
    {
        var reservationToDelete = _restaurantDbContext.Reservations.Where(c => c.Id == reservation.Id).FirstOrDefault();
        if (reservationToDelete != null)
        {
            _restaurantDbContext.Reservations.Remove(reservation);
            _restaurantDbContext.ChangeTracker.DetectChanges();
            Console.WriteLine(_restaurantDbContext.ChangeTracker.DebugView.LongView);
            _restaurantDbContext.SaveChanges();
        }
        else
            throw new ArgumentException("The restaurant to delete cannot be found");
    }

    public void EditReversion(Reservation reservation)
    {
        var reservationToUpdate = _restaurantDbContext.Reservations.FirstOrDefault(c => c.Id == reservation.Id);
        if (reservationToUpdate != null)
        {
            reservationToUpdate.date = reservation.date;
            _restaurantDbContext.Reservations.Update(reservationToUpdate);
            _restaurantDbContext.ChangeTracker.DetectChanges();
            Console.WriteLine(_restaurantDbContext.ChangeTracker.DebugView.LongView);
            _restaurantDbContext.SaveChanges();
        }
        else
            throw new ArgumentException("The restaurant to update cannot be found");
    }

    public IEnumerable<Reservation> GetAllReservations()
    {
        return _restaurantDbContext.Reservations.OrderBy(b => b.date).Take(20).AsNoTracking().AsEnumerable();
    }

    public Reservation? GetReservationById(ObjectId id)
    {
        return _restaurantDbContext.Reservations.AsNoTracking().FirstOrDefault(c => c.Id == id);
    }

    public IEnumerable<Reservation> GetReservationsByRestaurantId(ObjectId restaurantId)
    {
        return _restaurantDbContext.Reservations
            .Where(r => r.RestaurantId == restaurantId)
            .OrderBy(r => r.date)
            .AsNoTracking()
            .AsEnumerable();
    }
}
