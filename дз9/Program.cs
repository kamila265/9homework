using System;

//Интерфейсы 
public interface IMovable { void MoveHorizontal(int d); void MoveVertical(int d); }
public interface IColorable { void SetColor(string color); }


public abstract class Figure
{
    public string Color { get; protected set; }
    public bool IsVisible { get; set; }

    public Figure(string color)
    {
        Color = color;
        IsVisible = true; 
    }

    public void ToggleVisibility() { IsVisible = !IsVisible; }
    
    public virtual void PrintState()
    {
        Console.WriteLine($"Цвет: {Color}, Видимость: {(IsVisible ? "Да" : "Нет")}");
    }
}

//Точка 
public class Point : Figure, IMovable, IColorable
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y, string color) : base(color)
    {
        X = x; Y = y;
    }

    public void MoveHorizontal(int distance) { X += distance; }
    public void MoveVertical(int distance) { Y += distance; }
    public void SetColor(string color) { Color = color; }

    public override void PrintState()
    {
        Console.Write($"Точка (X:{X}, Y:{Y}). ");
        base.PrintState(); 
    }
}

//Окружность 
public class Circle : Point
{
    public double Radius { get; set; }

    public Circle(int x, int y, double radius, string color) : base(x, y, color)
    {
        Radius = radius;
    }

    public double GetArea() { return Math.PI * Radius * Radius; }

    public override void PrintState()
    {
        Console.Write($"Окружность (R:{Radius}). ");
        base.PrintState();
        Console.WriteLine($"   -> Площадь: {GetArea():F2}");
    }
}

//Прямоугольник 
public class Rectangle : Point
{
    public int Width { get; set; }
    public int Height { get; set; }

    public Rectangle(int x, int y, int w, int h, string color) : base(x, y, color)
    {
        Width = w; Height = h;
    }

    public double GetArea() { return Width * Height; }

    public override void PrintState()
    {
        Console.Write($"Прямоугольник (W:{Width}, H:{Height}). ");
        base.PrintState();
        Console.WriteLine($"   -> Площадь: {GetArea()}");
    }
}

class Program
{
    static void Main()
    {
        Circle c = new Circle(10, 10, 5.5, "Красный");
        Rectangle r = new Rectangle(0, 0, 4, 6, "Синий");

        Console.WriteLine("--- До перемещения ---");
        c.PrintState();
        r.PrintState();

        c.MoveHorizontal(5);
        c.SetColor("Зеленый");
        r.ToggleVisibility();

        Console.WriteLine("\n--- После перемещения/изменений ---");
        c.PrintState();
        r.PrintState();
    }
}