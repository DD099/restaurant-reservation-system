using System;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;

namespace MongoDb.Models;
[Collection("restaurants")]
public class Restaurant
{
    public ObjectId Id { get; set; }
    [Required(ErrorMessage = "You must provide a name")]
    [Display(Name = "Name")]
    public string? name { get; set; }
    [Required(ErrorMessage = "You must add a cusine type")]
    [Display(Name = "Cuisine")]
    public string? cuisine { get; set; }
    [Required(ErrorMessage = "You must add the borough of the restaurant")]
    public string? borough { get; set; }
}
