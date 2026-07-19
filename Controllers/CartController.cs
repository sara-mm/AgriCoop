using AgriCoop.Data;
using AgriCoop.Models;
using AgriCoop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AgriCoop.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // show cart
        public IActionResult Index()
        {
            var cart = GetCart();

            return View(cart);
        }

        // add to cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item == null)
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImagePath = product.ImagePath,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCart(cart);

            TempData["SuccessMessage"] = "تمت إضافة المنتج إلى السلة بنجاح!";

            return RedirectToAction("ProductDetails", "Store", new { id });
        }

        // delete from cart
        [HttpPost]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        // update quantity
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }

            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        // checkout
        [HttpPost]
        // checkout
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            // If the user is not logged in, send them to Login,
            // then bring them back to the Cart page after signing in.
            if (!User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new
                {
                    returnUrl = Url.Action("Index", "Cart")
                });
            }

            var cart = GetCart();

            if (cart.Count == 0)
            {
                TempData["ErrorMessage"] = "السلة فارغة.";

                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account", new
                {
                    returnUrl = Url.Action("Index", "Cart")
                });
            }

            Order order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.Now,
                TotalPrice = cart.Sum(x => x.Price * x.Quantity),
                Status = "قيد المعالجة"
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                OrderItem orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };

                _context.OrderItems.Add(orderItem);
            }

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            TempData["SuccessMessage"] = "تم إتمام الطلب بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // read cart from Session
        private List<CartItemViewModel> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItemViewModel>();
            }

            return JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson)
                   ?? new List<CartItemViewModel>();
        }

        // save cart in Session
        private void SaveCart(List<CartItemViewModel> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString("Cart", cartJson);
        }
    }
}