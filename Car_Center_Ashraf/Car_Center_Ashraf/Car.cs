
namespace Car_Center_Ashraf;

public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double Price { get; set; }

    public static int defaultId = 0;

    public Car(string brand, string model, double price, int year)

    {
        defaultId++;
        this.Id = defaultId;
        Brand = brand;
        Model = model;
        Price = price;
        Year = year;
    }
    public override string ToString()
    {
        return $"ID: {Id}, Brand: {Brand}, Model: {Model}, Year: {Year}, Price: {Price:C}";
    }
}
