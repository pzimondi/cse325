namespace ContosoPizza.Models;

// Simple data model for a pizza in our inventory
public class Pizza
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsGlutenFree { get; set; }
}