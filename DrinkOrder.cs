using CafeOrderSystem.CafeOrderSystem;
using System;
// demeli biz burda hesablamalri aparmalyiq
namespace CafeOrderSystem
{
    public class DrinkOrder
    {
        public int OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public DrinkType Drink { get; set; }
        public DrinkSize Size { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Price { get; set; }

        public DrinkOrder(int orderNumber, string customerName, DrinkType drink, DrinkSize size)
        {
            OrderNumber = orderNumber;
            CustomerName = customerName;
            Drink = drink;
            Size = size;
            Status = OrderStatus.New;
            Price = CalculatePrice();
        }

        private decimal CalculatePrice()
        {
            switch (Drink)
            {
                case DrinkType.Coffee:
                    switch (Size)
                    {
                        case DrinkSize.Small: return 3m; // burda 3 m yazmagimizin sebebi DECIMAL melumat tipinde oldugunu bildirir,menasi pul ve maliyye hesablamalarinda istifade olunur
                        case DrinkSize.Medium: return 4m;
                        case DrinkSize.Large: return 5m;
                    }
                    break;
                case DrinkType.Tea:
                    switch (Size)

                    {
                        case DrinkSize.Small: return 2m;
                        case DrinkSize.Medium: return 3m;
                        case DrinkSize.Large: return 4m;
                    }
                    break;
                case DrinkType.Juice:
                    switch (Size)
                    {
                        case DrinkSize.Small: return 4m;
                        case DrinkSize.Medium: return 5m;
                        case DrinkSize.Large: return 6m;
                    }
                    break;
                case DrinkType.Water:
                    switch (Size)
                    {
                        case DrinkSize.Small: return 1m;
                        case DrinkSize.Medium: return 2.5m;
                        case DrinkSize.Large: return 3m;
                    }
                    break;
            }

            return 0m;
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"Sifaris #{OrderNumber} statusu: {Status}");
        }

        public void DisplayOrder()
        {
            Console.WriteLine($"[Sifariş: {OrderNumber}] Müşteri: {CustomerName}  İcki: {Size} {Drink}  Status: {Status} | Qiymet: {Price} azn");
        }
    }
}