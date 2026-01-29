using System;
using MongoDb.Models;
using MongoDB.Bson;

namespace MongoDb.Services;

public interface IReservationService
{
    IEnumerable<Reservation> GetAllReservations();
    IEnumerable<Reservation> GetReservationsByRestaurantId(ObjectId restaurantId);
    Reservation? GetReservationById(ObjectId id);
    void AddReservation(Reservation newReservation);
    void EditReversion(Reservation updatedReservation);
    void DeleteReservation(Reservation reservationToDelete);
}
