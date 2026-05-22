namespace BlazingPizza.Data;

public class PizzaService
{
    private readonly Pizza[] _pizzas =
    {
        new Pizza
        {
            PizzaId = 1,
            Name = "Smoky Sunset",
            Description = "Slow-roasted brisket, charred red onion, and a chipotle drizzle.",
            Price = 13.50m,
            Vegetarian = false,
            Vegan = false
        },
        new Pizza
        {
            PizzaId = 2,
            Name = "Garden Riot",
            Description = "Roasted zucchini, sweet peppers, kalamata olives, and feta.",
            Price = 11.25m,
            Vegetarian = true,
            Vegan = false
        },
        new Pizza
        {
            PizzaId = 3,
            Name = "Verdant Vegan",
            Description = "Cashew mozzarella, sun-dried tomato, baby spinach, and basil oil.",
            Price = 12.00m,
            Vegetarian = true,
            Vegan = true
        },
        new Pizza
        {
            PizzaId = 4,
            Name = "Highland Heat",
            Description = "Spicy chorizo, jalapeno, smoked gouda, and a honey finish.",
            Price = 13.75m,
            Vegetarian = false,
            Vegan = false
        },
        new Pizza
        {
            PizzaId = 5,
            Name = "Pesto Picnic",
            Description = "Basil pesto base, cherry tomatoes, mozzarella, and toasted pine nuts.",
            Price = 11.50m,
            Vegetarian = true,
            Vegan = false
        },
        new Pizza
        {
            PizzaId = 6,
            Name = "Maple Morning",
            Description = "Crispy pancetta, caramelised onion, and a touch of maple.",
            Price = 12.75m,
            Vegetarian = false,
            Vegan = false
        }
    };

    public Task<Pizza[]> GetPizzasAsync()
    {
        // In a real app this would hit a database or API.
        // For now we just return the seed data wrapped in a Task.
        return Task.FromResult(_pizzas);
    }
}
