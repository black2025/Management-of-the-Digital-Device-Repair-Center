using System.IO;
using CustomerAccounts;
using Employees;
using Products;


namespace RepairOrders
{
    enum DeviceType
    {
        Laptop,
        Desktop,
        Printer
    }

    enum RepairStatus
    {
        Registered,
        InProgress,
        Completed,
        Cancelled
    }


    internal class RepairOrder
    {
        // Fields
        private string customerName;
        private string deviceModel;
        private decimal laborCost;
        private readonly List<OrderPartItem> parts = new List<OrderPartItem>();

        // Automatic Properties
        public long TrackingCode { get; set; }
        public DeviceType DeviceType { get; set; }
        public RepairStatus Status { get; set; }
        public bool IsPaid { get; set; }

        // Manual Properties
        public string CustomerName
        {
            get => customerName;
            set
            {
                Validators.ThrowIfNullOrWhiteSpace(value, nameof(CustomerName));
                customerName = value;
            }
        }

        public string DeviceModel
        {
            get => deviceModel;
            set
            {
                Validators.ThrowIfNullOrWhiteSpace(value, nameof(DeviceModel));
                deviceModel = value;
            }
        }

        public decimal LaborCost
        {
            get => laborCost;
            set
            {
                Validators.ThrowIfNegative(value, nameof(LaborCost));
                laborCost = value;
            }
        }

        // Constructor
        public RepairOrder (long trackingCode, DeviceType deviceType, string thisCustomerName, string thisDeviceModel, decimal thisLaborCost)
        {
            TrackingCode = trackingCode;
            DeviceType = deviceType;
            CustomerName = thisCustomerName;
            DeviceModel = thisDeviceModel;
            LaborCost = thisLaborCost;

            Status = RepairStatus.Registered;
            IsPaid = false;
        }


        private sealed class OrderPartItem
        {
            public Product Product { get; }
            public int Quantity { get; set; }

            public OrderPartItem (Product product, int quantity)
            {
                Product = product;
                Quantity = quantity;
            }
        }

        // Methods
        public void AddPart(Product product)
        {
            AddPart(product, 1);
        }

        public void AddPart(Product product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity Must Be Bigger Than 0");
            }

            if (Status == RepairStatus.Cancelled || Status == RepairStatus.Completed || Status == RepairStatus.InProgress)
            {
                throw new InvalidOperationException("Cannot add parts to a cancelled, completed, or in-progress repair order.");
            }

            foreach (OrderPartItem item in parts)
            {
                if (item.Product == product)
                {
                    item.Quantity += quantity;
                    return;
                }
            }

            parts.Add(new OrderPartItem(product, quantity));
        }

        public decimal CalculateTotal()
        {
            decimal total = LaborCost;

            foreach(OrderPartItem item in parts)
            {
                total += item.Product.Price * item.Quantity;
            }

            return total;
        }

        public decimal CalculateTotal(decimal discountPercent)
        {
            if (discountPercent < 0 || discountPercent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(discountPercent), "The Percent Entered Is Not Valid!, Please Choose Number Between 0 - 100 .");
            }

            decimal rawPrice = CalculateTotal();
            decimal finalPrice = rawPrice * (1 - discountPercent / 100m);
            
            return finalPrice;
        }

        public void CompletePayment(IPaymentOperations account, decimal discountPercent)
        {
            if (account == null) { throw new ArgumentNullException(nameof(account)); }
            else if (IsPaid == true) { throw new InvalidOperationException("This repair order has already been paid."); }
            else if (Status == RepairStatus.Cancelled) { throw new InvalidOperationException("Cannot complete payment for a cancelled repair order."); }

            foreach (OrderPartItem item in parts)
            {
                if (item.Product.Quantity < item.Quantity) { throw new InvalidOperationException($"Insufficient stock for part '{item.Product.Name}'."); }
            }

            decimal finalAmount = CalculateTotal(discountPercent);
            bool isPayingNow = account.Pay(finalAmount);

            if (isPayingNow == false) { return; }

            foreach (OrderPartItem item in parts)
            {
                item.Product.Quantity -= item.Quantity;
            }

            IsPaid = true;
            Status = RepairStatus.InProgress;
        }

        public void CompleteRepair()
        {
            if (!IsPaid)
            {
                throw new InvalidOperationException("Cannot complete repair before payment is completed.");
            }

            if (Status == RepairStatus.Cancelled)
            {
                throw new InvalidOperationException("Cannot complete a cancelled repair order.");
            }

            if (Status == RepairStatus.Completed)
            {
                throw new InvalidOperationException("This repair order is already completed.");
            }

            Status = RepairStatus.Completed;

            string logLine = $"Tracking: {TrackingCode} | Customer: {CustomerName} | Device: {DeviceType} - {DeviceModel} | Total: {CalculateTotal()}{Environment.NewLine}";
            File.AppendAllText("repair_history.txt", logLine);
        }
    }
}
