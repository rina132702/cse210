using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a customer located in the USA.
        Address address1 = new Address(
            "123 Oak Street",
            "Honolulu",
            "Hawaii",
            "USA");

        Customer customer1 = new Customer(
            "Sarah Williams", address1);

        // Create products for the first order.
        Product product1 = new Product(
            "Wireless Mouse", "P001", 25.99m, 2);

        Product product2 = new Product(
            "Keyboard", "P002", 49.99m, 1);

        Product product3 = new Product(
            "USB Cable", "P003", 9.99m, 3);

        Order order1 = new Order(customer1);

        order1.AddProduct(product1);
        order1.AddProduct(product2);
        order1.AddProduct(product3);

        // Create an international customer.
        Address address2 = new Address(
            "456 Maple Avenue",
            "Toronto",
            "Ontario",
            "Canada");

        Customer customer2 = new Customer(
            "Michael Johnson", address2);

        // Create products for the second order.
        Product product4 = new Product(
            "Headphones", "P004", 79.99m, 1);

        Product product5 = new Product(
            "Laptop Stand", "P005", 34.99m, 2);

        Product product6 = new Product(
            "Webcam", "P006", 59.99m, 1);

        Order order2 = new Order(customer2);

        order2.AddProduct(product4);
        order2.AddProduct(product5);
        order2.AddProduct(product6);

        // Display both orders.
        Console.WriteLine("================================");
        Console.WriteLine("     ONLINE ORDERING SYSTEM");
        Console.WriteLine("================================");

        DisplayOrder(order1, 1);
        DisplayOrder(order2, 2);
    }

    static void DisplayOrder(Order order, int orderNumber)
    {
        Console.WriteLine($"\nORDER #{orderNumber}");
        Console.WriteLine("--------------------------------");

        Console.WriteLine(order.GetPackingLabel());

        Console.WriteLine(order.GetShippingLabel());

        Console.WriteLine(
            $"\nShipping Cost: ${order.GetShippingCost():F2}");

        Console.WriteLine(
            $"Total Price: ${order.GetTotalPrice():F2}");

        Console.WriteLine("================================");
    }
}