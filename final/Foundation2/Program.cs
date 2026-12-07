using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        // order shipping to the USA
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Sarah Johnson", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Notebook", "NB100", 6.00m, 2));
        order1.AddProduct(new Product("Pen", "PN200", 3.00m, 1));
        orders.Add(order1);

        // order shipping to Canada
        Address address2 = new Address("45 Maple Ave", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("David Chen", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Headphones", "HP300", 25.00m, 1));
        order2.AddProduct(new Product("USB Cable", "UC400", 8.00m, 2));
        orders.Add(order2);

        foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine("Total Price: $" + order.GetTotal());
            Console.WriteLine("------------------------------");
        }
    }
}
