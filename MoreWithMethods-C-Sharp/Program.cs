// See https://aka.ms/new-console-template for more information

using MoreWithMethods;

Console.WriteLine("----------------------------------------");
Console.WriteLine("------------Callback Methods------------");

Sum(12, 15, ShowResult);
ShowResult(15, "");

Console.WriteLine("----------------------------------------");
Console.WriteLine("------------Anonymous Methods------------");

Subtract(50, 20, (result)=>
{
  Console.WriteLine($"Result for subtract is: {result}");
});//lambda expression

Sum(60, 10, (result, message) =>
{
  Console.WriteLine($"Result for sum is: {result}");
});

Sum(30, 10, (result, message) =>
{
  Console.WriteLine($"-------------Result is {result}-------------");
});

var show = delegate (int result)
{
  Console.WriteLine($"Result using delegate calling: {result}");
};

Subtract(10, 20, show);

show(50);

Console.WriteLine("-----------------------------------------");
Console.WriteLine("----------------Delegates----------------");

var calcMultiply = new Calculate(Multiply);
calcMultiply(15, 12);
calcMultiply(20, 20);
calcMultiply.Invoke(10, 20);

var calcSum = new Calculate(Add);
calcSum(10, 12);
calcSum(10, 20);

Console.WriteLine("-----------------------------------------");
Console.WriteLine("----------Delegate Multicasting----------");

var multiCalc = new Calculate(Add);
multiCalc += Multiply;

multiCalc(20, 30);

var circle = new Circle();
var circleDelegate = new Circle.CircleDelegate(circle.SHowInfo);
circleDelegate += circle.Area;
circleDelegate += circle.Perimeter;

circleDelegate.Invoke(15.2);

circleDelegate -= circle.Area;
circleDelegate -= circle.Perimeter;
circleDelegate -= circle.SHowInfo;
if (circleDelegate != null)
  circleDelegate(10);


#region Methods

void ShowResult(int result, string message)
{
  Console.WriteLine($"Result is => {result}");
}

void Add(int x, int y)
{
  Console.WriteLine($"{x} * {y} = {x + y}");
}

void Sum(int x, int y, Action<int, string> showResult)
{
  var result = x + y;
  showResult(result, "");
}

void Subtract(int x, int y, Action<int> showResult)
{
  var result = x - y;
  showResult(result);
}

void Multiply(int x, int y)
{
  Console.WriteLine($"{x} * {y} = {x*y}");
}
#endregion

public delegate void Calculate(int x, int y);
