using System.Collections.Generic;

public class Order
{
    private const decimal UsaShippingCost = 5.00m;
    private const decimal InternationalShippingCost = 35.00m;

    private List<Product> _products = new List<Product>();
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetTotalPrice()
    {
        decimal total = 0;

        foreach (Product product in _products)
        {
            total += product.GetTotalCost();
        }

        total += GetShippingCost();
        return total;
    }

    public string GetPackingLabel()
    {
        string label = "Packing Label:";

        foreach (Product product in _products)
        {
            label += $"\n{product.GetName()} (ID: {product.GetProductId()})";
        }

        return label;
    }

    public string GetShippingLabel()
    {
        return $"Shipping Label:\n{_customer.GetName()}\n{_customer.GetAddress().GetFullAddress()}";
    }

    private decimal GetShippingCost()
    {
        if (_customer.IsInUSA())
        {
            return UsaShippingCost;
        }

        return InternationalShippingCost;
    }
}
