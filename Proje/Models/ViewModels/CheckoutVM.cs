using System.Collections.Generic;

namespace Proje.Models.ViewModels
{
    public class CheckoutVM
    {
        public List<CartItemVM> Items { get; set; } = new();
        public decimal SubTotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }
    }
}
