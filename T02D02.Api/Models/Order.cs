// Models/Order.cs
using System;

namespace T02D02.Api.Models;

public class Order
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow; // ← новое поле
}