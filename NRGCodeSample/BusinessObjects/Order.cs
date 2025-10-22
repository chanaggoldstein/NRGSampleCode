/// <summary>
/// Represents a customer's order containing one or more items.
/// </summary>
public class Order
{
    public List<OrderItem> Items { get; } = new();
    public void AddItem(OrderItem item) => Items.Add(item);
   
    public decimal TotalWithoutDiscount
    {
        get
        {
            if (Items.Count == 0)
                return 0m;

            return Items.Sum(i => i.Total);
        }
    }
}