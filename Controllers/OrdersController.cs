using AndalCommerceAppService;
using AndalCommerceModels;
using ECommerceAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;



namespace ECommerceAPI.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        private readonly OrderAppService _orderAppService;

        public OrdersController()
        {
            _orderAppService = new OrderAppService();
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAllOrders()
        {
            var orders = _orderAppService.GetOrderHistory();
            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public ActionResult<Order> GetOrderById(Guid id)
        {
            var order = _orderAppService.GetOrder(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderViewModel order)
        {
            if (order == null)
            {
                return BadRequest("Order data is required.");
            }

            var newOrder = new Order
            {
                Name = order.Name,
                Phone = order.Phone,
                Address = order.Address,
                Postal = order.Postal,
                ShippingMethod = order.ShippingMethod,
                PaymentMethod = order.PaymentMethod
            };

            _orderAppService.CreateOrder(newOrder);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = newOrder.OrderId },
                newOrder);
        }

        [HttpPatch("{id:guid}")]
        public IActionResult UpdateOrder(Guid id, [FromBody] OrderViewModel order)
        {
            if (order == null)
            {
                return BadRequest("Order data is required.");
            }

            var existingOrder = _orderAppService.GetOrder(id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            existingOrder.Name = order.Name;
            existingOrder.Phone = order.Phone;
            existingOrder.Address = order.Address;
            existingOrder.Postal = order.Postal;
            existingOrder.ShippingMethod = order.ShippingMethod;
            existingOrder.PaymentMethod = order.PaymentMethod;

            _orderAppService.UpdateOrder(existingOrder);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteOrder(Guid id)
        {
            var existingOrder = _orderAppService.GetOrder(id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            _orderAppService.DeleteOrder(id);

            return NoContent();
        }
    }
}
    

