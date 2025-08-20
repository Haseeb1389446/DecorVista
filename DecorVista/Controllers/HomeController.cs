using DecorVista.Models;
using DecorVista.Models.Enums;
using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Session;
using System.Data;

namespace DecorVista.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _root;

        public HomeController(ApplicationDbContext context,  IWebHostEnvironment root)
        {
            _context = context;
            _root = root;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (ModelState.IsValid)
            {
                var row = _context.tbl_users.FirstOrDefault(a => a.user_name == username);
                if (row != null && row.user_password == password)
                {
                    var role = _context.roles.FirstOrDefault(rol => rol.Id == row.user_role);
                    HttpContext.Session.SetString("role", role.Role);
                    HttpContext.Session.SetString("mysession", row.user_id.ToString());
                    HttpContext.Session.SetString("myname", row.user_name);

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.message = "Incorrect Username or Password";

                    return RedirectToAction("Register");

                }
            }

            return View();
        }

        public IActionResult Register()
        {
            ViewBag.roles = _context.roles.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Register(User users, IFormFile user_image)
        {
            ViewBag.roles = _context.roles.ToList();

            if (ModelState.IsValid && user_image != null && user_image.Length > 0)
            {


                string ImagePath = Path.Combine(_root.WebRootPath, "Adminassests", "Userimages", user_image.FileName);
                using (FileStream fs = new FileStream(ImagePath, FileMode.Create))
                {
                    user_image.CopyTo(fs);
                }

                users.user_image = user_image.FileName;
                _context.tbl_users.Add(users);

                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Designers = _context.tbl_users
                .Where(u => u.user_role == 1)
                .Select(d => new SelectListItem
                {
                    Value = d.user_id.ToString(),
                    Text = d.user_name
                }).ToList();

            return View(new Appointment());
        }

        [HttpPost]
        public IActionResult Index(Appointment appointment)
        {
            var clientId = HttpContext.Session.GetString("mysession");
            if (string.IsNullOrEmpty(clientId))
            {
                TempData["error"] = "You must be logged in to make an appointment.";
                return RedirectToAction("Login");
            }
            appointment.ClientId = int.Parse(clientId);
            appointment.Status = AppointmentStatus.Pending;

            if (ModelState.IsValid)
            {
                _context.tbl_appointments.Add(appointment);
                _context.SaveChanges();
                TempData["success"] = "Appointment booked successfully!";

                return RedirectToAction("Index");

            }

            ViewBag.Designers = _context.tbl_users
                .Where(u => u.user_role == 1)
                .Select(d => new SelectListItem
                {
                    Value = d.user_id.ToString(),
                    Text = d.user_name
                }).ToList();

            return View(appointment);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Shop(Product pr)
        {
            var red = _context.tbl_product.ToList();
            return View(red);
        }

        public IActionResult UserAccount()
        {
            var id = HttpContext.Session.GetString("mysession");
            var data = _context.tbl_users.Where(u => u.user_id == int.Parse(id)).ToList();
            return View(data);
        }

        public IActionResult Productdetail(int id)
        {
            var row = _context.tbl_product.FirstOrDefault(c => c.product_id == id);
            return View(row);
        }

        public IActionResult Addtocart(int id)
        {
            var data = HttpContext.Session.GetString("mysession");
            List<User> users = _context.tbl_users.Where(c => c.user_id == int.Parse(data)).ToList();
            ViewData["users"] = users;
            var thor = _context.tbl_product.FirstOrDefault(c => c.product_id == id);
            
            return View(thor);
        }

        [HttpPost]

        public IActionResult Addtocart(Cart car)
        {
            _context.tbl_cart.Add(car);
            _context.SaveChanges();
            return RedirectToAction("cart");
            
        }
        public IActionResult cart(Cart cars)
        {
            var data = HttpContext.Session.GetString("mysession");
            List<User> users = _context.tbl_users.Where(c => c.user_id == int.Parse(data)).ToList();
            ViewData["users"] = users;
            var car = _context.tbl_cart.ToList();
            return View(car);
        }

        public IActionResult Checkout(int id)
        {
            var cartItem = _context.tbl_cart.FirstOrDefault(c => c.Cart_id == id);
            if (cartItem == null)
            {
                return NotFound();
            }

            var checkoutModel = new Checkout
            {
                product_name = cartItem.Product_name,
                product_quantity = cartItem.Product_quantity,
                Cart_price = cartItem.Product_price,
                Cart_total_price = cartItem.Product_total_price
            };

            ViewBag.CartId = id;
            return View(checkoutModel);
        }

        [HttpPost]
        public IActionResult Checkout(Checkout check, int cartId)
        {


            if (!ModelState.IsValid)
            {
                ViewBag.CartId = cartId;
                return View(check);
            }

            check.order_date = DateTime.Now;
            _context.tbl_checkout.Add(check);
            _context.SaveChanges();

            var cartItem = _context.tbl_cart.FirstOrDefault(c => c.Cart_id == cartId);
            if (cartItem != null)
            {
                _context.tbl_cart.Remove(cartItem);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }


        public IActionResult Orderlist()
        {
            var orders = _context.tbl_checkout.ToList();
            return View(orders);
        }

        public IActionResult Wishlist()
        {
            var product = _context.tbl_wishlist.ToList();
            return View(product);
        }

        [HttpPost]
        public IActionResult Addtowishlist(int productId)
        {
            var userIdString = HttpContext.Session.GetString("mysession");
            if (userIdString == null) return RedirectToAction("Login");

            var userId = int.Parse(userIdString!);

            var product = _context.tbl_product.FirstOrDefault(p => p.product_id == productId);
            if (product != null)
            {
                var wishlistItem = new Wishlist
                {
                    UserId = userId,
                    ProductId = product.product_id,
                    Product_name = product.product_name,
                    Price = product.product_price,
                };
                _context.tbl_wishlist.Add(wishlistItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Wishlist");
        }

        [HttpPost]
        public IActionResult Removefromwishlist(int wishlistId)
        {
            var item = _context.tbl_wishlist.Find(wishlistId);

            if (item != null)
            {
                _context.tbl_wishlist.Remove(item);
                _context.SaveChanges();

                TempData["AlertType"] = "success";
                TempData["AlertMessage"] = "Product removed from wishlist!";
            }
            else
            {
                TempData["AlertType"] = "error";
                TempData["AlertMessage"] = "Item not found in wishlist!";
            }

            return RedirectToAction("Wishlist");
        }

        public IActionResult User_email()
        {
            var std = HttpContext.Session.GetString("mysession");
            var tt = _context.tbl_users.Where(c => c.user_id == int.Parse(std)).ToList();
            return View(tt);
        }

        public IActionResult DesignerRegister()
        {
            return View();
        }

        //public IActionResult Designerlogin(string username, string password)
        //{
        //    var row = _context.tbl_designer.FirstOrDefault(a => a.n == username);
        //    if (row != null && row.designer_password == password)
        //    {
        //        HttpContext.Session.SetString("mysession", row.designer_id.ToString());
        //        return RedirectToAction("Index");
        //    }
        //    else
        //    {
        //        ViewBag.message = "Incorrect Username or Password";
        //        return RedirectToAction("Register");

        //    }
        //}

        //[HttpPost]

        //public IActionResult DesignerRegister(DesignerProfile designer, IFormFile designer_image)
        //{
        //    //  string ImagePath = Path.Combine(_env.WebRootPath, "/Adminassests/AdminImages", admin_image.FileName);
        //    string ImagePath = Path.Combine(_root.WebRootPath, "Adminassests", "DesignerImages", designer_image.FileName);
        //    string directoryPath = Path.Combine(_root.WebRootPath, "Adminassests", "DesignerImages");

        //    if (!Directory.Exists(directoryPath))
        //    {
        //        Directory.CreateDirectory(directoryPath);
        //    }
        //    try
        //    {
        //        using (FileStream fs = new FileStream(ImagePath, FileMode.Create))
        //        {
        //            designer_image.CopyTo(fs);
        //        }
        //        designer.ProfileImage = designer_image.FileName;
        //        _context.tbl_designer.Add(designer);
        //        _context.SaveChanges();
        //        return RedirectToAction("Register");
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log or handle the error
        //        Console.WriteLine($"Error saving image: {ex.Message}");
        //    }
        //    return RedirectToAction("Register");
        //}

        /*Designer Work*/

        //public IActionResult Appointments()
        //{
        //    var designers = _context.tbl_designer.ToList();  w8 kre..
        //    return View(designers);
        //}

        // Designer Logic 

        /*        // GET: Add Portfolio
                public IActionResult AddPortfolio()
                {
                    return View();
                }

                // POST: Add Portfolio
                [HttpPost]
                public IActionResult AddPortfolio(Portfolio portfolio, IFormFile projectImageFile)
                {
                        //var loggedInDesignerId = HttpContext.Session.GetInt32("DesignerId");
                    var loggedInDesignerId = HttpContext.Session.GetString("mysession");

                    if (ModelState.IsValid)
                    {

                        //var loggedInDesignerId = Context.Session.GetInt32("DesignerId");

                        if (projectImageFile != null && projectImageFile.Length > 0)
                        {
                            string fileName = Path.GetFileName(projectImageFile.FileName);
                            string folderPath = Path.Combine(_root.WebRootPath, "Adminassests", "PortfolioImages");

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string savePath = Path.Combine(folderPath, fileName);
                            using (var fs = new FileStream(savePath, FileMode.Create))
                            {
                                projectImageFile.CopyTo(fs);
                            }

                            portfolio.ProjectImage = fileName;
                        }

                        portfolio.UploadedDate = DateTime.Now;
                        _context.tbl_portfolio.Add(portfolio);
                        _context.SaveChanges();

                        return RedirectToAction("PortfolioList");
                    }

                    return View(portfolio);
                }
        */

        [HttpGet]
        public IActionResult AddPortfolio()
        {
            // Assuming session is stored as string and contains DesignerId
            var designerIdString = HttpContext.Session.GetString("mysession");

            if (!string.IsNullOrEmpty(designerIdString) && int.TryParse(designerIdString, out int designerId))
            {
                ViewBag.DesignerId = designerId;
            }
            else
            {
                // Redirect to login or show error if session missing
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public IActionResult AddPortfolio(Portfolio portfolio, IFormFile ProjectImageFile)
        {
            var designerIdString = HttpContext.Session.GetString("mysession");

            if (!string.IsNullOrEmpty(designerIdString) && int.TryParse(designerIdString, out int designerId))
            {
                portfolio.DesignerId = designerId;
            }
            else
            {
                ModelState.AddModelError("", "Session expired. Please log in again.");
                return View(portfolio);
            }

            if (ModelState.IsValid)
            {
                if (ProjectImageFile != null && ProjectImageFile.Length > 0)
                {
                    string fileName = Path.GetFileName(ProjectImageFile.FileName);
                    string folderPath = Path.Combine(_root.WebRootPath, "Adminassests", "PortfolioImages");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string savePath = Path.Combine(folderPath, fileName);
                    using (var fs = new FileStream(savePath, FileMode.Create))
                    {
                        ProjectImageFile.CopyTo(fs);
                    }

                    portfolio.ProjectImage = fileName;
                }

                portfolio.UploadedDate = DateTime.Now;
                _context.tbl_portfolio.Add(portfolio);
                _context.SaveChanges();

                return RedirectToAction("PortfolioList");
            }

            return View(portfolio);
        }

        // GET: Edit Portfolio
        public IActionResult EditPortfolio(int id)
        {
            var portfolio = _context.tbl_portfolio.FirstOrDefault(p => p.PortfolioId == id);
            if (portfolio == null)
            {
                return NotFound();
            }
            return View(portfolio);
        }

        // POST: Edit Portfolio
        [HttpPost]
        public IActionResult EditPortfolio(Portfolio portfolio, IFormFile projectImageFile)
        {
            if (ModelState.IsValid)
            {
                var existingPortfolio = _context.tbl_portfolio.FirstOrDefault(p => p.PortfolioId == portfolio.PortfolioId);
                if (existingPortfolio == null)
                {
                    return NotFound();
                }

                // Update text fields
                existingPortfolio.ProjectTitle = portfolio.ProjectTitle;
                existingPortfolio.Description = portfolio.Description;
                existingPortfolio.DesignerId = portfolio.DesignerId;

                // Handle image update
                if (projectImageFile != null && projectImageFile.Length > 0)
                {
                    string fileName = Path.GetFileName(projectImageFile.FileName);
                    string folderPath = Path.Combine(_root.WebRootPath, "Adminassests", "PortfolioImages");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string savePath = Path.Combine(folderPath, fileName);
                    using (var fs = new FileStream(savePath, FileMode.Create))
                    {
                        projectImageFile.CopyTo(fs);
                    }

                    existingPortfolio.ProjectImage = fileName;
                }

                _context.SaveChanges();

                return RedirectToAction("PortfolioList");
            }

            return View(portfolio);
        }

        [HttpPost]
        public IActionResult FetchBlog(Blogs blog)
    {
            var data = _context.tbl_bolg.ToList();
            return View(data);
    }

        public IActionResult Servic()
        {
            
            return View();
        }

        public IActionResult Gallery()
        {
            var inspirations = _context.tbl_inspirationimage.ToList();

            return View(inspirations);
        }

        /*Designer Work*/

        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MyAppointments()
        {
            var clientId = HttpContext.Session.GetString("mysession");
            if (string.IsNullOrEmpty(clientId))
            {
                TempData["error"] = "Please login to view your appointments.";
                return RedirectToAction("Login");
            }

            var appointments = _context.tbl_appointments
                .Where(a => a.ClientId == int.Parse(clientId))
                .Select(a => new
                {
                    a.AppointmentDate,
                    a.Message,
                    a.Status,
                    DesignerName = a.Designer.user_name
                })
                .ToList();

            return View(appointments);
        }
    }
}

  
