
using System.Collections.Generic;
using CateringDataLogic;

namespace CateringBusinessLogic
{
    public class CateringService
    {
        private readonly ICateringRepository repository;

        public CateringService(ICateringRepository repository)
        {
            this.repository = repository;
        }

        public void SubmitOrder(CateringOrder order)
        {
            order.OrderStatus = "Pending";
            repository.SaveOrder(order);
        }

        public List<CateringOrder> GetOrders()
        {
            return repository.GetOrders();
        }

        public CateringOrder? GetOrderById(int orderId)
        {
            List<CateringOrder> orders = repository.GetOrders();

            return orders.Find(o => o.OrderId == orderId);
        }

        public bool AcceptOrder(int orderId)
        {
            List<CateringOrder> orders = repository.GetOrders();

            CateringOrder? order = orders.Find(o => o.OrderId == orderId);

            if (order == null)
                return false;

            order.OrderStatus = "Accepted";
            repository.UpdateOrder(order);

            return true;
        }

        public bool DeclineOrder(int orderId)
        {
            List<CateringOrder> orders = repository.GetOrders();

            CateringOrder? order = orders.Find(o => o.OrderId == orderId);

            if (order == null)
                return false;

            order.OrderStatus = "Declined";
            repository.UpdateOrder(order);

            return true;
        }
    }
}
