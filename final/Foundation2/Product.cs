public class Product
{
    private string _name;
    private string _id;
    private decimal _unitPrice;
    private int _quantity;

    public Product(string name, string id, decimal unitPrice, int quantity)
    {
        _name = name;
        _id = id;
        _unitPrice = unitPrice;
        _quantity = quantity;
    }

    public decimal GetTotalCost()
    {
        return _unitPrice * _quantity;
    }

    public string GetLabelText()
    {
        return _name + " (ID: " + _id + ")";
    }
}
