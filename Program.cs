using Employees;
using Products;
using RepairOrders;
using CustomerAccounts;
using System.IO;


namespace RepairCenter
{
    class Program
    {
        static void Main(string[] args)
        {
            Product[] products = new Product[5];
            Employee[] employees = new Employee[3];
            RepairOrder[] orders = new RepairOrder[20];
            int orderCount = 0;

            CustomerAccount customerAccount = null;
            while (customerAccount == null)
            {
                try
                {
                    Console.Write("Enter Customer Name: ");
                    string ownerName = Console.ReadLine();

                    Console.Write("Enter Account Number: ");
                    int accountNumber = int.Parse(Console.ReadLine());

                    Console.Write("Enter Initial Balance: ");
                    decimal balance = decimal.Parse(Console.ReadLine());

                    customerAccount = new CustomerAccount(balance, ownerName, accountNumber);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message} Try again.");
                }
            }

            for (int i = 0; i < products.Length; i++)
            {
                while (products[i] == null)
                {
                    try
                    {
                        Console.WriteLine($"\n--- Product {i + 1} ---");
                        Console.Write("Enter Product Name: ");
                        string name = Console.ReadLine();

                        Console.WriteLine("Category: 0=RAM, 1=SSD, 2=Battery, 3=Display, 4=Other");
                        Console.Write("Choose Category Number: ");
                        int categoryNum = int.Parse(Console.ReadLine());


                        if (!Enum.IsDefined(typeof(PartCategory), categoryNum))
                        {
                            throw new ArgumentOutOfRangeException(nameof(categoryNum), "Invalid category number.");
                        }

                        PartCategory category = (PartCategory)categoryNum;

                        Console.Write("Enter Price: ");
                        decimal price = decimal.Parse(Console.ReadLine());

                        Console.Write("Enter Quantity: ");
                        int quantity = int.Parse(Console.ReadLine());

                        products[i] = new Product(name, price, quantity, category);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message} Try again.");
                    }
                }
            }

            for (int i = 0; i < employees.Length; i++)
            {
                while (employees[i] == null)
                {
                    try
                    {
                        Console.WriteLine($"\n--- Employee {i + 1} ---");
                        Console.WriteLine("1. Technician, 2. Receptionist");
                        Console.Write("Choose Employee Type: ");
                        int empType = int.Parse(Console.ReadLine());

                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Base Salary: ");
                        decimal baseSalary = decimal.Parse(Console.ReadLine());

                        Console.Write("Enter Overtime Hours: ");
                        int overtimeHours = int.Parse(Console.ReadLine());

                        Console.Write("Enter Overtime Minutes (0-59): ");
                        int overtimeMinutes = int.Parse(Console.ReadLine());

                        Console.Write("Enter Overtime Hourly Rate: ");
                        decimal overtimeRate = decimal.Parse(Console.ReadLine());

                        switch (empType)
                        {
                            case 1:
                                employees[i] = new Technician(name, baseSalary, overtimeHours, overtimeMinutes, overtimeRate);
                                break;

                            case 2:
                                Console.Write("Enter Handled Orders: ");
                                int handledOrders = int.Parse(Console.ReadLine());

                                Console.Write("Enter Bonus Per Order: ");
                                decimal bonusPerOrder = decimal.Parse(Console.ReadLine());

                                employees[i] = new Receptionist(name, baseSalary, overtimeHours, overtimeMinutes, overtimeRate, handledOrders, bonusPerOrder);
                                break;

                            default:
                                throw new ArgumentOutOfRangeException(nameof(empType), "Employee type must be 1 or 2.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message} Try again.");
                    }
                }
            }

            Console.WriteLine("\nSetup finished.");
            
            bool isRunning = true;
            while (isRunning)
            {
                try
                {
                    Console.WriteLine("\n=== Repair Center Menu ===");
                    Console.WriteLine("1. View available spare parts");
                    Console.WriteLine("2. Restock / Update part price");
                    Console.WriteLine("3. Register a new repair order");
                    Console.WriteLine("4. Add spare part to an order");
                    Console.WriteLine("5. Deposit to customer account");
                    Console.WriteLine("6. Pay repair order");
                    Console.WriteLine("7. Complete repair");
                    Console.WriteLine("8. Employees salary report");
                    Console.WriteLine("9. Search order by tracking code");
                    Console.WriteLine("10. View repair history file");
                    Console.WriteLine("0. Exit");
                    Console.Write("Select an option: ");

                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("\n--- Available Spare Parts ---");
                            bool anyAvailable = false;

                            for (int i = 0; i < products.Length; i++)
                            {
                                if (products[i] == null || !products[i].IsAvailable)
                                {
                                    continue;
                                }

                                anyAvailable = true;
                                Console.WriteLine($"[{i}] {products[i].Name} | Category: {products[i].Category} | Qty: {products[i].Quantity} | Price: {products[i].Price}");
                            }

                            if (!anyAvailable)
                            {
                                Console.WriteLine("No spare parts are currently available.");
                            }
                            break;

                        case 2:
                            Console.WriteLine("\n--- Spare Parts List ---");
                            for (int i = 0; i < products.Length; i++)
                            {
                                if (products[i] != null)
                                {
                                    Console.WriteLine($"[{i}] {products[i].Name} | Category: {products[i].Category} | Qty: {products[i].Quantity} | Price: {products[i].Price}");
                                }
                            }

                            Console.Write("Select part index: ");
                            int partIdx = int.Parse(Console.ReadLine());
                            if (partIdx < 0 || partIdx >= products.Length || products[partIdx] == null)
                            {
                                throw new ArgumentOutOfRangeException(nameof(partIdx), "Invalid part index.");
                            }

                            Console.WriteLine("1. Add stock only");
                            Console.WriteLine("2. Add stock and update price");
                            Console.Write("Choose action: ");
                            int stockAction = int.Parse(Console.ReadLine());

                            Console.Write("Enter quantity to add: ");
                            int addQty = int.Parse(Console.ReadLine());

                            if (stockAction == 1)
                            {
                                products[partIdx].AddStock(addQty);
                            }
                            else if (stockAction == 2)
                            {
                                Console.Write("Enter new price: ");
                                decimal newPrice = decimal.Parse(Console.ReadLine());
                                products[partIdx].AddStock(addQty, newPrice);
                            }
                            else
                            {
                                throw new ArgumentOutOfRangeException(nameof(stockAction), "Invalid action choice.");
                            }
                            break;

                        case 3:
                            if (orderCount >= orders.Length)
                            {
                                Console.WriteLine("Repair orders capacity is full.");
                                break;
                            }

                            Console.Write("Enter tracking code: ");
                            long trackingCode = long.Parse(Console.ReadLine());

                            Console.WriteLine("Device Type: 0=Laptop, 1=Desktop, 2=Printer");
                            Console.Write("Choose device type number: ");
                            int deviceNum = int.Parse(Console.ReadLine());
                            if (!Enum.IsDefined(typeof(DeviceType), deviceNum))
                            {
                                throw new ArgumentOutOfRangeException(nameof(deviceNum), "Invalid device type.");
                            }
                            DeviceType deviceType = (DeviceType)deviceNum;

                            Console.Write("Enter customer name: ");
                            string orderCustomerName = Console.ReadLine();

                            Console.Write("Enter device model: ");
                            string deviceModel = Console.ReadLine();

                            Console.Write("Enter labor cost: ");
                            decimal laborCost = decimal.Parse(Console.ReadLine());

                            orders[orderCount] = new RepairOrder(trackingCode, deviceType, orderCustomerName, deviceModel, laborCost);
                            orderCount++;
                            Console.WriteLine("Repair order registered successfully.");
                            break;

                        case 4:
                            if (orderCount == 0)
                            {
                                Console.WriteLine("No repair orders registered yet.");
                                break;
                            }

                            Console.WriteLine("\n--- Registered Repair Orders ---");
                            for (int i = 0; i < orderCount; i++)
                            {
                                Console.WriteLine($"[{i}] Tracking: {orders[i].TrackingCode} | Customer: {orders[i].CustomerName} | Device: {orders[i].DeviceModel} | Status: {orders[i].Status}");
                            }

                            Console.Write("Select order index: ");
                            int addPartOrderIdx = int.Parse(Console.ReadLine());
                            if (addPartOrderIdx < 0 || addPartOrderIdx >= orderCount)
                            {
                                throw new ArgumentOutOfRangeException(nameof(addPartOrderIdx), "Invalid order index.");
                            }

                            Console.WriteLine("\n--- Spare Parts ---");
                            for (int i = 0; i < products.Length; i++)
                            {
                                if (products[i] != null)
                                {
                                    Console.WriteLine($"[{i}] {products[i].Name} | Stock: {products[i].Quantity} | Price: {products[i].Price}");
                                }
                            }

                            Console.Write("Select part index: ");
                            int selectedPartIdx = int.Parse(Console.ReadLine());
                            if (selectedPartIdx < 0 || selectedPartIdx >= products.Length || products[selectedPartIdx] == null)
                            {
                                throw new ArgumentOutOfRangeException(nameof(selectedPartIdx), "Invalid part index.");
                            }

                            Console.Write("Enter quantity to add: ");
                            int partQty = int.Parse(Console.ReadLine());

                            orders[addPartOrderIdx].AddPart(products[selectedPartIdx], partQty);
                            Console.WriteLine("Part added to repair order successfully.");
                            break;

                        case 5:
                            Console.Write("Enter deposit amount: ");
                            decimal depositAmount = decimal.Parse(Console.ReadLine());

                            customerAccount.Deposit(depositAmount);
                            Console.WriteLine($"Current balance: {customerAccount.GetBalance()}");
                            break;

                        case 6:
                            if (orderCount == 0)
                            {
                                Console.WriteLine("No repair orders registered yet.");
                                break;
                            }

                            Console.WriteLine("\n--- Repair Orders ---");
                            for (int i = 0; i < orderCount; i++)
                            {
                                Console.WriteLine($"[{i}] Tracking: {orders[i].TrackingCode} | Customer: {orders[i].CustomerName} | Total (no discount): {orders[i].CalculateTotal()} | Paid: {orders[i].IsPaid} | Status: {orders[i].Status}");
                            }

                            Console.Write("Select order index to pay: ");
                            int payOrderIdx = int.Parse(Console.ReadLine());
                            if (payOrderIdx < 0 || payOrderIdx >= orderCount)
                            {
                                throw new ArgumentOutOfRangeException(nameof(payOrderIdx), "Invalid order index.");
                            }

                            decimal rawTotal = orders[payOrderIdx].CalculateTotal();
                            decimal discountPercent = 0m;

                            Console.Write("Enter discount code (or press Enter for none): ");
                            string discountCode = (Console.ReadLine() ?? string.Empty).Trim();

                            if (string.Equals(discountCode, "FIX10", StringComparison.OrdinalIgnoreCase))
                            {
                                discountPercent = 10m;
                            }
                            else if (rawTotal > 20_000_000m)
                            {
                                discountPercent = 5m;
                                Console.WriteLine("Order total is above 20,000,000. 5% automatic discount applied.");
                            }

                            bool wasAlreadyPaid = orders[payOrderIdx].IsPaid;
                            orders[payOrderIdx].CompletePayment(customerAccount, discountPercent);
                            if (!wasAlreadyPaid && orders[payOrderIdx].IsPaid)
                            {
                                Console.WriteLine($"Current customer balance: {customerAccount.GetBalance()}");
                            }
                            break;

                        case 7:
                            if (orderCount == 0)
                            {
                                Console.WriteLine("No repair orders registered yet.");
                                break;
                            }

                            Console.WriteLine("\n--- Repair Orders ---");
                            for (int i = 0; i < orderCount; i++)
                            {
                                Console.WriteLine($"[{i}] Tracking: {orders[i].TrackingCode} | Customer: {orders[i].CustomerName} | Paid: {orders[i].IsPaid} | Status: {orders[i].Status}");
                            }

                            Console.Write("Select order index to complete: ");
                            int completeOrderIdx = int.Parse(Console.ReadLine());
                            if (completeOrderIdx < 0 || completeOrderIdx >= orderCount)
                            {
                                throw new ArgumentOutOfRangeException(nameof(completeOrderIdx), "Invalid order index.");
                            }

                            orders[completeOrderIdx].CompleteRepair();
                            Console.WriteLine("Repair marked as Completed.");
                            break;

                        case 8:
                            Console.WriteLine("\n--- Employees Salary Report ---");
                            for (int i = 0; i < employees.Length; i++)
                            {
                                if (employees[i] != null)
                                {
                                    Console.WriteLine($"[{i + 1}] Name: {employees[i].Name} | Role: {employees[i].GetType().Name} | Total Salary: {employees[i].CalculateSalary()}");
                                }
                            }
                            break;

                        case 9:
                            if (orderCount == 0)
                            {
                                Console.WriteLine("No repair orders registered yet.");
                                break;
                            }

                            Console.Write("Enter tracking code to search: ");
                            long searchCode = long.Parse(Console.ReadLine());

                            RepairOrder foundOrder = null;
                            for (int i = 0; i < orderCount; i++)
                            {
                                if (orders[i].TrackingCode == searchCode)
                                {
                                    foundOrder = orders[i];
                                    break;
                                }
                            }

                            if (foundOrder == null)
                            {
                                Console.WriteLine("No repair order found with this tracking code.");
                            }
                            else
                            {
                                Console.WriteLine("\n--- Order Details ---");
                                Console.WriteLine($"Tracking Code: {foundOrder.TrackingCode}");
                                Console.WriteLine($"Customer: {foundOrder.CustomerName}");
                                Console.WriteLine($"Device: {foundOrder.DeviceType} - {foundOrder.DeviceModel}");
                                Console.WriteLine($"Status: {foundOrder.Status} | Paid: {foundOrder.IsPaid}");
                                Console.WriteLine($"Labor Cost: {foundOrder.LaborCost} | Total Cost: {foundOrder.CalculateTotal()}");
                            }
                            break;

                        case 10:
                            string historyFilePath = "repair_history.txt";
                            if (File.Exists(historyFilePath))
                            {
                                Console.WriteLine("\n--- Repair History ---");
                                Console.WriteLine(File.ReadAllText(historyFilePath));
                            }
                            else
                            {
                                Console.WriteLine("No repair history file found yet.");
                            }
                            break;

                        case 0:
                            isRunning = false;
                            Console.WriteLine("Exiting program...");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please choose a number between 0 and 10.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input format. Please enter a valid number.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}