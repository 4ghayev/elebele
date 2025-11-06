
namespace Car_Center_Ashraf;

public static class Methods
{
    public static Car AddCarToList()
    {
        Console.Write("Avtomobilin markasini daxil edin:");
        string brand = Console.ReadLine();
        Console.Write("Avtomobilin modelini daxil edin:");
        string model = Console.ReadLine();
        Console.WriteLine("Avtomobilin ilini daxil edin:");
        int  year = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Avtomobilin qiymetini daxil edin:");
        double price = Convert.ToDouble(Console.ReadLine());
        Car car = new Car(brand, model, price, year);
        return car;
    }

     


}
