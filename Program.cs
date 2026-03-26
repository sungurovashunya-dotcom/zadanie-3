using System;

class Rectangle
{
    
    public double height;  
    public double width;   
    public void Show()
    {
        Console.WriteLine($"Прямоугольник: высота = {height}, ширина = {width}");
    }
    public double Perimetr()
    {
        return 2 * height + 2 * width;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Rectangle rect = new Rectangle();
        rect.height = 2;
        rect.width = 3;
        rect.Show();
        double perimeter = rect.Perimetr();
        Console.WriteLine($"Периметр прямоугольника = {perimeter}");

        Console.ReadKey(); 
    }
}
