using System;
using System.Text;

namespace Solid4
{
    interface IPriceable
    {
        void SetPrice(double price);
    }

    interface IDiscountable
    {
        void ApplyDiscount(String discount);
        void ApplyPromocode(String promocode);
    }

    interface IPhysicalProduct
    {
        void SetColor(byte color);
        void SetSize(byte size);
    }


    // Книжка: потрібна Ціна та Знижки, але не потрібен Колір/Розмір.
    class Book : IPriceable, IDiscountable
    {
        private double _price;

        public void SetPrice(double price)
        {
            _price = price;
            Console.WriteLine($"Book price set to {_price}.");
        }

        public void ApplyDiscount(string discount)
        {
            Console.WriteLine($"Discount {discount} applied to book.");
        }

        public void ApplyPromocode(string promocode)
        {
            Console.WriteLine($"Promocode {promocode} applied to book.");
        }
    }

    // Верхній Одяг: потрібні всі атрибути (Ціна, Знижки, Колір/Розмір).
    class Outerwear : IPriceable, IDiscountable, IPhysicalProduct
    {
        private double _price;
        private byte _color;
        private byte _size;

        public void SetPrice(double price)
        {
            _price = price;
            Console.WriteLine($"Outerwear price set to {_price}.");
        }

        public void ApplyDiscount(string discount)
        {
            Console.WriteLine($"Discount {discount} applied to outerwear.");
        }

        public void ApplyPromocode(string promocode)
        {
            Console.WriteLine($"Promocode {promocode} applied to outerwear.");
        }

        public void SetColor(byte color)
        {
            _color = color;
            Console.WriteLine($"Outerwear color set to {_color}.");
        }

        public void SetSize(byte size)
        {
            _size = size;
            Console.WriteLine($"Outerwear size set to {_size}.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("--- Книжка (Book) ---");
            Book myBook = new Book();
            myBook.SetPrice(500.0);
            myBook.ApplyDiscount("20%");

            Console.WriteLine("\n--- Верхній Одяг (Outerwear) ---");
            Outerwear myJacket = new Outerwear();
            myJacket.SetPrice(3500.0);
            myJacket.SetSize(48);
            myJacket.SetColor(1);
            myJacket.ApplyPromocode("NEWYEAR");

            Console.ReadKey();
        }
    }
}