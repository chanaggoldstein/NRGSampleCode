/// <summary>
/// Represents a single item in an order with a name, price, and quantity.
/// </summary>
public class OrderItem
{
    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }

    public OrderItem(string name, decimal price, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Item name cannot be empty.", nameof(name));

        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public decimal Total => Price * Quantity;
}
