using Eborda_Act2_FoodOrdering.Models;

namespace Eborda_Act2_FoodOrdering.Services
{
    public class OrderService
    {
        private List<FoodItem> _cartItems = new List<FoodItem>();

        public List<FoodItem> CartItems => _cartItems;
        public decimal TotalAmount => _cartItems.Sum(item => item.Price * item.Quantity);

        public event Action? OnChange;

        public void AddToCart(FoodItem menuItem)
        {
            var existingItem = _cartItems.FirstOrDefault(item => item.ItemId == menuItem.ItemId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                _cartItems.Add(new FoodItem
                {
                    ItemId = menuItem.ItemId,
                    ItemName = menuItem.ItemName,
                    Description = menuItem.Description,
                    Price = menuItem.Price,
                    CategoryId = menuItem.CategoryId,
                    CategoryName = menuItem.CategoryName,
                    Quantity = 1
                });
            }

            NotifyStateChanged();
        }

        public void RemoveFromCart(FoodItem menuItem)
        {
            var existingItem = _cartItems.FirstOrDefault(item => item.ItemId == menuItem.ItemId);

            if (existingItem != null)
            {
                if (existingItem.Quantity > 1)
                {
                    existingItem.Quantity--;
                }
                else
                {
                    _cartItems.Remove(existingItem);
                }

                NotifyStateChanged();
            }
        }

        public void ClearCart()
        {
            _cartItems.Clear();
            NotifyStateChanged();
        }

        public void UpdateQuantity(int itemId, int quantity)
        {
            var existingItem = _cartItems.FirstOrDefault(item => item.ItemId == itemId);

            if (existingItem != null)
            {
                if (quantity <= 0)
                {
                    _cartItems.Remove(existingItem);
                }
                else
                {
                    existingItem.Quantity = quantity;
                }

                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}