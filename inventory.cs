using System;
using System.Collections.Generic;
using System.Linq;

namespace FoodBankInventory
{
    public class Inventory
    {
        private readonly List<FoodItem> _items = new List<FoodItem>();

        public void Add(FoodItem item)
        {
            // Optional: merge if same name+category+expiration already exists
            var existing = _items.FirstOrDefault(i =>
                i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase) &&
                i.Category.Equals(item.Category, StringComparison.OrdinalIgnoreCase) &&
                i.ExpirationDate.Date == item.ExpirationDate.Date
            );

            if (existing != null)
            {
                existing.Quantity += item.Quantity;
            }
            else
            {
                _items.Add(item);
            }
        }

        public bool DeleteByIndex(int index)
        {
            if (index < 0 || index >= _items.Count) return false;
            _items.RemoveAt(index);
            return true;
        }

        public IReadOnlyList<FoodItem> GetAll()
        {
            return _items;
        }

        public bool IsEmpty()
        {
            return _items.Count == 0;
        }
    }
}