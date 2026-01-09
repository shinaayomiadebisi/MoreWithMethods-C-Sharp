namespace MoreWithMethods
{
  internal class Circle
  {
    public delegate void CircleDelegate(double radius);

    public void SHowInfo(double radius)
    {
      Console.WriteLine($"****** Circle operation for a circle with radius {radius} ******");
    }

    public void Area(double radius)
    {
      Console.WriteLine($"Circle area is \"{radius * radius * Math.PI}\"");
    }

    public void Perimeter(double radius)
    {
      Console.WriteLine($"Circle perimeter is \"{2 * radius * Math.PI}\"");
    }
  }
}