using System;

namespace PrinciplesDemo
{
    // ===================== DRY =====================
    public class OrderService
    {
        private void PrintOrder(string action, string productName, int quantity, double price)
        {
            double totalPrice = quantity * price;
            Console.WriteLine($"Order for {productName} {action}. Total: {totalPrice}");
        }

        public void CreateOrder(string productName, int quantity, double price)
        {
            PrintOrder("created", productName, quantity, price);
        }

        public void UpdateOrder(string productName, int quantity, double price)
        {
            PrintOrder("updated", productName, quantity, price);
        }
    }

    public class Vehicle
    {
        private string _type;

        public Vehicle(string type)
        {
            _type = type;
        }

        public void Start()
        {
            Console.WriteLine($"{_type} is starting");
        }

        public void Stop()
        {
            Console.WriteLine($"{_type} is stopping");
        }
    }

    // ===================== KISS =====================
    public class Calculator
    {
        public void Add(int a, int b)
        {
            Console.WriteLine(a + b);
        }
    }

    public class Singleton
    {
        private static Singleton _instance;
        private Singleton() { }

        public static Singleton Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new Singleton();
                return _instance;
            }
        }

        public void DoSomething()
        {
            Console.WriteLine("Doing something...");
        }
    }

    public class Client
    {
        public void Execute()
        {
            Singleton.Instance.DoSomething();
        }
    }

    // ===================== YAGNI =====================
    public class Circle
    {
        private double _radius;

        public Circle(double radius)
        {
            _radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * _radius * _radius;
        }
    }

    public class MathOperations
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
    }

    // ===================== Main =====================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DRY ===");
            var orderService = new OrderService();
            orderService.CreateOrder("Phone", 2, 499.99);
            orderService.UpdateOrder("Phone", 3, 499.99);

            var car = new Vehicle("Car");
            var truck = new Vehicle("Truck");
            car.Start();
            truck.Start();
            car.Stop();
            truck.Stop();

            Console.WriteLine("\n=== KISS ===");
            var calculator = new Calculator();
            calculator.Add(5, 7);

            var client = new Client();
            client.Execute();

            Console.WriteLine("\n=== YAGNI ===");
            var circle = new Circle(5);
            Console.WriteLine($"Circle area: {circle.CalculateArea():F2}");

            var mathOps = new MathOperations();
            Console.WriteLine($"Addition result: {mathOps.Add(10, 15)}");
        }
    }
}

