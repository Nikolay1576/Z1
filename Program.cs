namespace Z1;

class Program
{
    static void Main(string[] args)
    {
        Car myCar = new Car();

        myCar.brand = "Жигули";
        myCar.number = "Т144ТО";
        myCar.mileage = 10350;

        myCar.Show();           
                        
        int age = 5;
        double s = myCar.AverageMileage(age);
        Console.WriteLine($"Средний пробег за {age} лет = {s} км/год");
    }
}
