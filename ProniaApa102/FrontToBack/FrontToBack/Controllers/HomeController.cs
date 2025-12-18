using FrontToBack.DAL;
using FrontToBack.Models;
using FrontToBack.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FrontToBack.Controllers
{
    public class HomeController : Controller
    {


        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        //List<Slider> sliders = new List<Slider>
        //{
        //    new Slider
        //    {
        //        SubTitle = "Welcome to our website",
        //        Title = "Discover Our Amazing Products",
        //        Description = "Explore a wide range of high-quality products tailored to meet your needs. From the latest gadgets to stylish apparel, we have something for everyone.",
        //        ImageUrl = "1-1-524x617.png",
        //        Order = 2,
        //        IsDeleted=false,
        //        CreatedAt = DateTime.Now,
        //    },
        //    new Slider
        //    {
        //        SubTitle = "Summer Sale is Here",
        //        Title = "Up to 50% Off on Selected Items",
        //        Description = "Don't miss out on our exclusive summer sale! Enjoy massive discounts on a variety of products. Hurry, offer valid while stocks last!",
        //        ImageUrl = "1-2-524x617.png",
        //        Order = 3,
        //        IsDeleted=false,
        //        CreatedAt = DateTime.Now,
        //    },
        //    new Slider
        //    {
        //        SubTitle = "New Arrivals",
        //        Title = "Check Out the Latest Trends",
        //        Description = "Stay ahead of the fashion curve with our new arrivals. Discover the latest styles and trends that will keep you looking fresh and fashionable.",
        //        ImageUrl = "indir.jpeg",
        //        Order = 1,
        //        IsDeleted=false,
        //        CreatedAt = DateTime.Now,
        //    }
        //};

        //public IActionResult Test()
        //{
        //    _context.Sliders.AddRange(sliders);
        //    _context.SaveChanges();
        //    return Ok();
        //}

        public async Task<IActionResult> Index()
        {

            //_context.AddRange(sliders);
            //_context.SaveChanges();
            List<Slider> sliders = await _context.Sliders.OrderBy(s => s.Order).ToListAsync();
            List<Shipping> shippings = await _context.Shippings.OrderBy(s => s.Order).ToListAsync();
            List<Client> clients = await _context.Clients.OrderBy(s => s.Order).ToListAsync();
            List<Product> products = await _context.Products.Include(p => p.ProductImages.Where(pi=>pi.IsPrimary != null)).ToListAsync();

            HomeWM homeWm = new HomeWM
            {
                Sliders = sliders,
                Shippings = shippings,
                Clients = clients,
                Products = products
            };
            return View(homeWm);
        }
    }
}