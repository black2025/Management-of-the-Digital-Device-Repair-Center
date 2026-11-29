using Employees;

namespace Products
{
    public enum PartCategory
    {
        RAM,
        SSD,
        Battery,
        Display,
        Other
    }

    class Product
    {
        private decimal price;
        private int quantity;

        public string Name { get; set; }
        public PartCategory Category { get; set; }
        public decimal Price
        {
            get => price;
            set
            {
                Validators.ThrowIfNegative(value, nameof(Price));
                price = value;
            }
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                Validators.ThrowIfNegative((decimal)value, nameof(Quantity));
                quantity = value;
            }
        }

        public Product(string name, decimal price, int quantity, PartCategory category)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }

        public bool IsAvailable
        {
            get
            {
                if (Quantity >= 1)
                {
                    return true;
                }
                else { return false; }
            }
        }

        public decimal GetTotalValue()
        {
            decimal total = Quantity * Price;
            return total;
        }

        public void AddStock(int quantity)
        {
            if (quantity >= 0)
            {
                Quantity += quantity;
                Console.WriteLine("New Quantity Applied Successfully!");
            }
            else
            {
                Validators.ThrowIfNegative(quantity, nameof(Quantity));
            }
        }

        public void AddStock(int quantity, decimal newPrice)
        {
            if (quantity >= 0 && newPrice >= 0)
            {
                Quantity += quantity;
                Price = newPrice;
                Console.WriteLine("Both Quantity And Price Has Been Set");
            }
            else if ( quantity < 0 || newPrice < 0)
            {
                throw new Exception("The number you entered is lower than 0!");
            }
        }
    }

}
