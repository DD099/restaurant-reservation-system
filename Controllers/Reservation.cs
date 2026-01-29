using System;
using Microsoft.AspNetCore.Mvc;
using MongoDb.Models;
using MongoDb.Services;
using MongoDb.ViewModels;
using MongoDB.Bson;

namespace MongoDb.Controllers;

public class ReservationController :Controller
{
    private readonly IReservationService _ReservationService;
    private readonly IRestaurantService _RestaurantService;
    public ReservationController(IReservationService reservationService,IRestaurantService restaurantService)
    {
        _RestaurantService = restaurantService;
        _ReservationService = reservationService;
    }
    public IActionResult Index()
    {
        ReservationListViewModel viewModel = new ReservationListViewModel()
        {
            Reservations = _ReservationService.GetAllReservations(),
        };
        return View(viewModel);
    }
    public IActionResult Add(ObjectId restaurantId)
    {
        var selectedRestaurant = _RestaurantService.GetRestaurantById(restaurantId);
        if (selectedRestaurant == null)
        {
            TempData["ErrorMessage"] = "Restaurant not found.";
            return RedirectToAction("Index", "Restaurant");
        }

        ReservationAddViewModel reservationAddViewModel = new ReservationAddViewModel();
        reservationAddViewModel.Reservation = new Reservation();
        reservationAddViewModel.Reservation.RestaurantId = selectedRestaurant.Id;
        reservationAddViewModel.Reservation.RestaurantName = selectedRestaurant.name;
        reservationAddViewModel.Reservation.date = DateTime.UtcNow;

        return View(reservationAddViewModel);
    }
    [HttpPost]
    public IActionResult Add(ReservationAddViewModel reservationAddViewModel)
    {
        if (ModelState.IsValid)
        {
            _ReservationService.AddReservation(reservationAddViewModel.Reservation);
            TempData["ReservationAdded"] = "Reservation added successfully";
            return RedirectToAction("Index", "Restaurant");
        }
        return View(reservationAddViewModel);
    }
    public IActionResult Edit(ObjectId id)
    {
        if (id == null || id == ObjectId.Empty)
        {
            return NotFound();
        }
        var selectedReservation = _ReservationService.GetReservationById(id);
        return View(selectedReservation);
    }
    [HttpPost]
    public IActionResult Edit(Reservation reservation)
    {
        try
        {
            var existingReservation = _ReservationService.GetReservationById(reservation.Id);
            if (existingReservation!=null)
            {
                _ReservationService.EditReversion(reservation);
                return RedirectToAction("Index");
            }
            else
            {
                return BadRequest();
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Reversation with ID not found, please try again!");
        }
        return View(reservation);
    }
    public IActionResult Delete(ObjectId id)
    {
        if (id == null || id == ObjectId.Empty)
        {
            return NotFound();
        }
        var selectedRestaurant = _RestaurantService.GetRestaurantById(id);
        return View(selectedRestaurant);
    }
    [HttpPost]
    public IActionResult Delete(Reservation reservation)
    {
        if (reservation.Id == ObjectId.Empty)
        {
            ViewData["ErrorMessage"] = "Deleting the reservation failed, invalid ID";
            return View();
        }
        try

        {
            _ReservationService.DeleteReservation(reservation);
            TempData["RestaurantDeleted"] = "Reservation deleted succesfully";
            return RedirectToAction("Index");
        }
        catch (Exception ex)

        {
            ViewData["Error Message"] = $"Deleting the restaurant failed, please try again!";
        }
        var selectedReservation = _ReservationService.GetReservationById(reservation.Id);
        return View(selectedReservation);
    }
}
