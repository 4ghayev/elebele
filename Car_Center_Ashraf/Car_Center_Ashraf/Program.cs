
using Car_Center_Ashraf;

List<Car> carList = new List<Car>();
Car car = new Car("BMW", "M5", 1241.0, 2006);
Car car1 = new Car("Merc", "cls", 17321, 2010);
carList.Add(car);
carList.Add(car1);

BURAGEL:
Console.WriteLine("----------------------------------------");
Console.WriteLine("\n\n----------RENT AND SELLING----------");
Console.WriteLine("1.Car Sale");
Console.WriteLine("2.Rent a Car");
Console.WriteLine("3.Bank");
Console.WriteLine("------------------------------");
Console.Write("Seciminizi edin:");
int choice = Convert.ToInt32(Console.ReadLine());
switch (choice)
{
    case 1:
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("\n\n----------CAR SELLING----------");
        Console.WriteLine("1.Masin elave et");
        Console.WriteLine("2.Masinlara bax");
        Console.WriteLine("3.Masin sil");
        Console.WriteLine("4.Masinlari filtrle");
        Console.WriteLine("5.Masini qiymete gore cesidle.");
        Console.WriteLine("6.Masin al");
        Console.WriteLine("-----------------------------------");
        Console.Write("Istediyiniz secimi daxil edin:");
        int choice1 = Convert.ToInt32(Console.ReadLine());
        switch (choice1)
        {
            case 1:
                carList.Add(Methods.AddCarToList());
                goto BURAGEL;

            case 2:
                foreach (var item in carList)
                {
                    Console.WriteLine(item);
                }
                goto BURAGEL;
            case 3:
                Console.WriteLine("Silmek istediyiniz id-ni daxil edin.");
                int some = Convert.ToInt32(Console.ReadLine());
                carList.Remove(carList.Find(x => x.Id == some));
                goto BURAGEL;
            case 4:
                Console.WriteLine("Baslangic ili daxil edin.");
                int user_year = Convert.ToInt32(Console.ReadLine());
                var filteredCars = carList.Where(c => c.Year > user_year).ToList();
                foreach (var item in filteredCars)
                {
                    Console.WriteLine(item);
                }
                goto BURAGEL;
            case 5:
                var carList2 = carList.OrderBy(c => c.Year).ToList();
                foreach (var item in carList2)
                {
                    Console.WriteLine(item);
                }
                goto BURAGEL;
            case 6:
                Console.WriteLine("almaq istediyiniz masinin id-ni daxil edin");
                int car_id = Convert.ToInt32(Console.ReadLine());
                var user_car = carList.Where(c => c.Id == car_id);
                Console.WriteLine(user_car);
                goto BURAGEL;
        }
        break;
    case 2:
        Console.WriteLine("Masin Icaresi");
        break;
    case 3:
        Console.WriteLine("Bank Hesabi");
        break;
}

//    1 masin elave et 
//    2 masinlara bax
//    3 masin sil
//    4 masinlari filtrle
//    5 masinlari cesidle
//    6 masini al