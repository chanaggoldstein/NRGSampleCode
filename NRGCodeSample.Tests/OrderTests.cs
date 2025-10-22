[TestFixture]
public class OrderTests
{
    [Test]
    public void Order_AddItem_IncreasesCount()
    {
        var order = new Order();
        var item = new OrderItem("Laptop", 1000m, 1);
        order.AddItem(item);

        Assert.AreEqual(1, order.Items.Count);
        Assert.AreEqual(1000m, order.TotalWithoutDiscount);
    }
}