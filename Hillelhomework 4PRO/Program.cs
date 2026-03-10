using Hillelhomework_4PRO;

Warehouse warehouse = new Warehouse();

WarehouseLogger logger = new WarehouseLogger();
logger.Subscribe(warehouse);

List<string> products = new List<string>
{
    "Apple", "Banana", "", "Cherry", "  ", "Date", "Elderberry", "", "Fig", "Grape"
};

ProductProcessor processor = new ProductProcessor();
processor.LoadProducts(warehouse, products);

Console.WriteLine("\nDone! Checking warehouse contents:");
for (int i = 0; i < products.Count; i++)
{
    string item = warehouse[i];
    if (item != null)
        Console.WriteLine($"  Slot {i}: {item}");
}