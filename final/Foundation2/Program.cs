using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: a customer in the USA
        Address address1 = new Address("123 Maple Street", "St. Louis", "MO", "USA");
        Customer customer1 = new Customer("Alex Johnson", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-1001", 19.99m, 2));
        order1.AddProduct(new Product("USB-C Cable", "UC-2040", 8.50m, 3));
        order1.AddProduct(new Product("Laptop Stand", "LS-3305", 34.00m, 1));

        // Order 2: a customer outside the USA
        Address address2 = new Address("88 Queen Street West", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Sophie Tremblay", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Mechanical Keyboard", "MK-4472", 79.95m, 1));
        order2.AddProduct(new Product("Desk Mat", "DM-5120", 15.25m, 2));

        DisplayOrder(order1);
        DisplayOrder(order2);
    }

    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: ${order.GetTotalPrice():F2}");
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }
}
