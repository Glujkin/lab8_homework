using lab8_homework.model;
using System;

namespace MyNamespace
{
    public class System
    {
        public string Version { get; set; } = "1.0";
    }
}

public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public Point Position { get; set; }

    public Rectangle(int width, int height, Point position)
    {
        Width = width;
        Height = height;
        Position = position;
    }

    public int CalculateArea()
    {
        return Width * Height;
    }

    public int CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }

    public bool ContainsPoint(Point point)
    {
        return point.X >= Position.X &&
               point.X <= Position.X + Width &&
               point.Y >= Position.Y &&
               point.Y <= Position.Y + Height;
    }
}

public class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public void PrintInfo()
    {
        global::System.Console.WriteLine("Информация об автомобиле:");
        global::System.Console.WriteLine($"Марка: {Brand}");
        global::System.Console.WriteLine($"Модель: {Model}");
        global::System.Console.WriteLine($"Год выпуска: {Year}");
        global::System.Console.WriteLine($"Пробег: {Mileage} км");
        global::System.Console.WriteLine();
    }
}

public class ValueChecker
{
    public void CheckType(object input)
    {
        Type type = input.GetType();

        if (type.IsValueType)
        {
            global::System.Console.WriteLine($"Значимый тип: {type.Name}");
        }
        else
        {
            global::System.Console.WriteLine($"Ссылочный тип: {type.Name}");
        }
    }
}

class Program
{
    static void Main()
    {
        MyNamespace.System mySystem = new MyNamespace.System();

        Car car1 = new Car
        {
            Brand = "Toyota",
            Model = "Camry",
            Year = 2018,
            Mileage = 65000
        };

        Car car2 = new Car
        {
            Brand = "Ford",
            Model = "Focus",
            Year = 2020,
            Mileage = 32000
        };

        car1.PrintInfo();
        car2.PrintInfo();

        User user = new User
        {
            Name = "Тимофей Шишкин",
            Email = "ShishkinT@mail.ru",
            IsActive = true
        };

        global::System.Console.WriteLine($"Пользователь: {user.Name}");
        global::System.Console.WriteLine($"Email: {user.Email}");
        global::System.Console.WriteLine($"Статус: {(user.IsActive ? "Активен" : "Неактивен")}");
        global::System.Console.WriteLine();

        ValueChecker checker = new ValueChecker();

        checker.CheckType(5);
        checker.CheckType("Hello");
        checker.CheckType(3.14f);
        checker.CheckType(new object());
        checker.CheckType(user);
        checker.CheckType(car1);

        Rectangle rect = new Rectangle(20, 15, new Point(25, 15));

        global::System.Console.WriteLine($"Прямоугольник: позиция ({rect.Position.X},{rect.Position.Y}), ширина {rect.Width}, высота {rect.Height}");
        global::System.Console.WriteLine($"Площадь: {rect.CalculateArea()}");
        global::System.Console.WriteLine($"Периметр: {rect.CalculatePerimeter()}");
        global::System.Console.WriteLine();

        Point point1 = new Point(15, 15);
        Point point2 = new Point(5, 5);
        Point point3 = new Point(25, 20);

        global::System.Console.WriteLine($"Точка ({point1.X},{point1.Y}) внутри прямоугольника: {rect.ContainsPoint(point1)}");
        global::System.Console.WriteLine($"Точка ({point2.X},{point2.Y}) внутри прямоугольника: {rect.ContainsPoint(point2)}");
        global::System.Console.WriteLine($"Точка ({point3.X},{point3.Y}) внутри прямоугольника: {rect.ContainsPoint(point3)}");
    }
}