using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dop
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
    interface IDiscountable
    {
        void ApplyDiscount(double percent);
        double GetDiscountedPrice();
    }
    class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public double Price;
        private double discountPercent = 0; 
    }
}
