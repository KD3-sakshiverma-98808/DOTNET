using FoodOrdering.DTOs;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.Controllers
{
    [ApiController]
    [Route("order")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext db;

        public OrdersController(AppDbContext context)
        {
            db = context;
        }

        [HttpPost]
        public IActionResult PlaceOrder(PlaceOrderDto dto)
        {
            if (dto.CartItems == null || dto.CartItems.Count == 0)
            {
                return BadRequest(ResultHelper.Failure("Cart is empty"));
            }

            int uid = int.Parse(User.FindFirst("uid").Value);
            if (!db.Users.Any(u => u.Uid == uid))
            {
                return NotFound(ResultHelper.Failure("User not found"));
            }

            // total is calculated here from database price, not taken from client
            decimal total = 0;
            List<OrderDetail> details = new List<OrderDetail>();

            foreach (var item in dto.CartItems)
            {
                var food = db.Food.FirstOrDefault(f => f.Fid == item.Fid);
                if (food == null)
                {
                    return BadRequest(ResultHelper.Failure("Food not found with id " + item.Fid));
                }
                if (item.Quantity <= 0)
                {
                    return BadRequest(ResultHelper.Failure("Quantity must be more than 0"));
                }

                OrderDetail detail = new OrderDetail();
                detail.Fid = food.Fid;
                detail.Quantity = item.Quantity;
                detail.Price = food.Price;
                details.Add(detail);

                total = total + food.Price * item.Quantity;
            }

            // transaction: order and its items are saved together or not at all
            using var transaction = db.Database.BeginTransaction();

            Order order = new Order();
            order.Uid = uid;
            order.TotalAmount = total;
            order.OrderDate = DateTime.Now;

            db.Orders.Add(order);
            db.SaveChanges();   // Oid is generated here

            foreach (var detail in details)
            {
                detail.Oid = order.Oid;
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();
            transaction.Commit();

            return Ok(ResultHelper.Success(order));
        }

        [HttpGet]
        public IActionResult GetMyOrders()
        {
            int uid = int.Parse(User.FindFirst("uid").Value);
            var orders = db.Orders.Where(o => o.Uid == uid).ToList();
            return Ok(ResultHelper.Success(orders));
        }
    }
}
