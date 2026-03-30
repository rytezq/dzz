using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dzz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            Car car2 = new Car("BMW","X3");
            Car car3 = new Car("Mersedes","AMG GT",2024,30000000);

            car1.Display();
            car2.Display();
            car3.Display();
        }
    }
    class Car
    {
        public string Brand;
        public string Model;
        public int Year;
        public int Price;
        
        public Car()
        {
            Brand = "Неопределено";
            Model = "Неопределено";
            Year = 0; 
            Price = 0;
            Console.WriteLine("Создана машина по умолчанию");
        }
        public Car(string brand, string model) : this() 
        {
            Brand = brand;
            Model = model;
            Console.WriteLine("Машине присвоили бренд и модель");
        }
        public Car(string brand, string model, int year, int price)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
            Console.WriteLine("Создана машина со всеми параметрами");
        }
        public void Display()
        {
            Console.WriteLine($"Бренд машины: {Brand}. Марка машины: {Model}. Год выпуска: {Year}. Цена машины: {Price}.");
        }
    }
}
