using System;

namespace FoodBankInventory
{
    public class FoodItem
    {
        public string Name { get; private set; }
        public string Category { get; private set; }
        public int Quantity { get; set; }
        public DateTime ExpirationDate { get; private set; }

        // Constructor sets all info when added (per instructions)
        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            ExpirationDate = expirationDate;
        }

        public bool IsExpired()
        {
            return ExpirationDate.Date < DateTime.Today;
        }

        public int DaysUntilExpiration()
        {
            return (ExpirationDate.Date - DateTime.Today).Days;
        }

        public override string ToString()
        {
            string status;
            if (IsExpired()) status = "EXPIRED";
            else
            {
                int days = DaysUntilExpiration();
                status = days == 0 ? "Expires TODAY" : $"Expires in {days} day(s)";
            }

            return $"{Name} | {Category} | Qty: {Quantity} | Exp: {ExpirationDate:yyyy-MM-dd} | {status}";
        }
    }
}