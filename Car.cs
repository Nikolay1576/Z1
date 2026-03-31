namespace Z1;

using System;

public class Car
{
    public string brand;
    public string number;
    public int mileage;

    public Car() { }

    public void Show()
    {
        Console.WriteLine("---Данные автомобиля---");
        Console.WriteLine($"Марка      : {brand}");
        Console.WriteLine($"Гос. номер : {number}");
        Console.WriteLine($"Пробег (км): {mileage}");
    }

    public double AverageMileage(int age)
    {
        return (double)mileage / age;
    }
}