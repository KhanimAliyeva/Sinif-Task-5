using System;
using System.Collections.Generic;

namespace SinifTask
{
    public delegate bool ProductFilter(Product product);

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCategory { get; set; }
        public double ProductPrice { get; set; }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            //TASK 1
            //List<IPayment> payments = new List<IPayment>
            //{
            //new CardPayment(),
            //new CashPayment()
            // };

            //foreach (var payment in payments)
            //{
            //    Console.WriteLine(payment.GetPaymentInfo());
            //    payment.Pay(50);
            //    Console.WriteLine();
            //}

            //TASK 2

            //InMemoryRepository<Student> repository = new InMemoryRepository<Student>();
            //Student student1 = new Student("Khanim", "Aliyeva");
            //Student student2 = new Student("Samaya", "Aliyeva");
            //Student student3 = new Student("Fatima", "Javadzadeh");
            //repository.Add(student1);
            //repository.Add(student2);
            //repository.Add(student3);
            //repository.Remove(student1);
            //foreach (var student in repository.GetAll())
            //{
            //    student.ShowInfo();
            //}

            ///TASK 3
            ///
            //List<Product> products = new List<Product>
            //{
            //    new Product { ProductId = 1, ProductName = "Laptop", ProductCategory = "Electronics", ProductPrice = 1200 },
            //    new Product { ProductId = 3, ProductName = "Headphones", ProductCategory = "Electronics", ProductPrice = 150 },
            //    new Product { ProductId = 4, ProductName = "Apple", ProductCategory = "Food", ProductPrice = 1 },
            //    new Product { ProductId = 5, ProductName = "Monitor", ProductCategory = "Electronics", ProductPrice = 300 }
            //};

            //ProductFilter expensiveFilter = p => p.ProductPrice > 100;
            //var expensiveProducts = FilterProducts(products, expensiveFilter);
            //Console.WriteLine("Products with price > 100:");
            //foreach (var p in expensiveProducts)
            //    Console.WriteLine($"{p.ProductName} - {p.ProductPrice}");

            //Console.WriteLine("-------------------------------------------------");

            //ProductFilter electronicsFilter = p => p.ProductCategory == "Electronics";
            //var electronicsProducts = FilterProducts(products, electronicsFilter);
            //Console.WriteLine("Electronics products:");
            //foreach (var p in electronicsProducts)
            //    Console.WriteLine($"{p.ProductName} - {p.ProductCategory}");

            //Console.WriteLine("-------------------------------------------------");

            //ProductFilter nameAFilter = p => p.ProductName.StartsWith("A");
            //var productsStartingWithA = FilterProducts(products, nameAFilter);
            //Console.WriteLine("Products starting with 'A':");
            //foreach (var p in productsStartingWithA)
            //    Console.WriteLine($"{p.ProductName}");
        }

        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> filteredProducts = new List<Product>();

            foreach (var product in products)
            {
                if (filter(product))
                {
                    filteredProducts.Add(product);
                }
            }

            return filteredProducts;
        }
    }
}



public interface IPayment
{
    public void Pay(decimal amount);
public string GetPaymentInfo();

}

public interface IRepository<T>
{
    public void Add(T entity);
    public void Remove(T entity);

    public List<T> GetAll();
}

class InMemoryRepository<T>
{
    public InMemoryRepository()
    {
        list = new List<T>();
    }
    public List<T> list;
    public void Add(T entity)
    {
        list.Add(entity);
    }
    public void Remove(T entity)
    {
        list.Remove(entity);
    }
    public List<T> GetAll()
    {
        if (list.Count == 0)
        {
            Console.WriteLine("List Boshdur.");
        }
        return list;



    }
}

class Student
{
    public int Id { get; set; } = 0;
    public string Name { get; set; }

    public string Surname { get; set; }

    public Student(string name, string surname)
    {
        Id++;
        Name = name;
        Surname = surname;

    }

    public void ShowInfo()
    {
        Console.WriteLine($" ID : {Id} , Name : {Name} , Surname: {Surname} ");
    }
}

class CardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Kartla odenildi : {amount}");
    }

    public string GetPaymentInfo()
    {
        return "Kartla odenish sistemi.";
    }
}

public class CashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Nagd odenildi : {amount}");
    }

    public string GetPaymentInfo()
    {
        return "Nagd odenish sistemi.";
    }
}

