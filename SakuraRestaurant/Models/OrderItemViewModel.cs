using Microsoft.AspNetCore.Mvc;

namespace SakuraRestaurant.Models
{
    public class OrderItemViewModel
    {
        public int ProductId { get; set; } // Product ID
        public string ProductName { get; set; } // Product name
        public int Quantity { get; set; } // Product quantity
        public decimal Price { get; set; } // Product price

    }
}
