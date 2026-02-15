public interface IVehicle
{
    void Drive();
    void Refuel();
}

// Класс Автомобиль (Car
public class Car : IVehicle
{
    public string Brand { get; }
    public string Model { get; }
    public string FuelType { get; }
    public Car(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }
    public void Drive()
    {
        Console.WriteLine($"Car {Brand} {Model} is driving.");
    }
    public void Refuel()
    {
        Console.WriteLine($"Car refueled with {FuelType}.");
    }
}

// создание класса Мотоцикл (Motorcycle)
public class Motorcycle : IVehicle
{
    public string Type { get; }
    //обьем двигателя
    public int EngineVolume { get; }
    public Motorcycle(string type, int engineVolume)
    {
        Type = type;
        EngineVolume = engineVolume;
    }
    public void Drive()
    {
        Console.WriteLine($"Motorcycle ({Type}) is driving.");
    }
    public void Refuel()
    {
        Console.WriteLine("Motorcycle refueled.");
    }
}
// создание класса Грузовик (Truck)
public class Truck : IVehicle
{
    //грузоподьемность
    public int LoadCapacity { get; }
    //количество осей
    public int Axles { get; }
    public Truck(int loadCapacity, int axles)
    {
        LoadCapacity = loadCapacity;
        Axles = axles;
    }
    public void Drive()
    {
        Console.WriteLine($"Truck with {LoadCapacity} kg capacity is moving.");
    }
    public void Refuel()
    {
        Console.WriteLine("Truck refueled.");
    }
}
// создание класса Автобус (Bus)
public class Bus : IVehicle
{
    //количетсво мест
    public int Seats { get; }
    //маршрут
    public string Route { get; }
    public Bus(int seats, string route)
    {
        Seats = seats;
        Route = route;
    }
    public void Drive()
    {
        Console.WriteLine($"Bus driving on route {Route} with {Seats} seats.");
    }
    public void Refuel()
    {
        Console.WriteLine("Bus refueled.");
    }
}
//Создайте абстрактный класс "VehicleFactory"
public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}
//Создайте производные фабрики для каждого типа транспортных средств:
public class CarFactory : VehicleFactory
{
    private string _brand;
    private string _model;
    private string _fuel;
    public CarFactory(string brand, string model, string fuel)
    {
        _brand = brand;
        _model = model;
        _fuel = fuel;
    }
    public override IVehicle CreateVehicle()
    {
        return new Car(_brand, _model, _fuel);
    }
}
// создание класса Мотоцикл (Motorcycle)
public class MotorcycleFactory : VehicleFactory
{
    private string _type;
    private int _engine;
    public MotorcycleFactory(string type, int engine)
    {
        _type = type;
        _engine = engine;
    }
    public override IVehicle CreateVehicle()
    {
        return new Motorcycle(_type, _engine);
    }
}
// создание класса Грузовик (Truck)
public class TruckFactory : VehicleFactory
{
    private int _capacity;
    private int _axles;
    public TruckFactory(int capacity, int axles)
    {
        _capacity = capacity;
        _axles = axles;
    }
    public override IVehicle CreateVehicle()
    {
        return new Truck(_capacity, _axles);
    }
}
// создание класса Автобус (Bus)
public class BusFactory : VehicleFactory
{
    private int _seats;
    private string _route;
    public BusFactory(int seats, string route)
    {
        _seats = seats;
        _route = route;
    }
    public override IVehicle CreateVehicle()
    {
        return new Bus(_seats, _route);
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("1 - Car");
        Console.WriteLine("2 - Motorcycle");
        Console.WriteLine("3 - Truck");
        Console.WriteLine("4 - Bus");
        if (!int.TryParse(Console.ReadLine(), out int choice)) return;
        VehicleFactory factory;
        if (choice == 1)
            factory = CreateCarFactory();
        else if (choice == 2)
            factory = CreateMotorcycleFactory();
        else if (choice == 3)
            factory = CreateTruckFactory();
        else if (choice == 4)
            factory = CreateBusFactory();
        else
        {
            Console.WriteLine("Wrong choice");
            return;
        }
        IVehicle vehicle = factory.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }
    static VehicleFactory CreateCarFactory()
    {
        Console.Write("Brand: ");
        string brand = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        Console.Write("Fuel: ");
        string fuel = Console.ReadLine();

        return new CarFactory(brand, model, fuel);
    }
    static VehicleFactory CreateMotorcycleFactory()
    {
        Console.Write("Type: ");
        string type = Console.ReadLine();

        Console.Write("Engine volume: ");
        int engine = int.Parse(Console.ReadLine());

        return new MotorcycleFactory(type, engine);
    }
    static VehicleFactory CreateTruckFactory()
    {
        Console.Write("Capacity: ");
        int cap = int.Parse(Console.ReadLine());

        Console.Write("Axles: ");
        int axles = int.Parse(Console.ReadLine());

        return new TruckFactory(cap, axles);
    }
    static VehicleFactory CreateBusFactory()
    {
        Console.Write("Seats: ");
        int seats = int.Parse(Console.ReadLine());
        Console.Write("Route: ");
        string route = Console.ReadLine();
        return new BusFactory(seats, route);
    }
}



