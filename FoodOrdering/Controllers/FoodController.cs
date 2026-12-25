using FoodOrdering.DTOs;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.Controllers
{
    [ApiController]
    [Route("food")]
    public class FoodController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly IWebHostEnvironment env;

        public FoodController(AppDbContext context, IWebHostEnvironment environment)
        {
            db = context;
            env = environment;
        }

        // note: there is no admin role, so any logged in user can add food
        [Authorize]
        [HttpPost]
        public IActionResult AddFood([FromForm] FoodCreateDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name) || dto.Price <= 0)
            {
                return BadRequest(ResultHelper.Failure("Name and valid price are required"));
            }

            string fileName = null;

            if (dto.Image != null)
            {
                string extension = Path.GetExtension(dto.Image.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    return BadRequest(ResultHelper.Failure("Only jpg and png images are allowed"));
                }

                // new name, so two images with same name don't replace each other
                fileName = Guid.NewGuid().ToString() + extension;

                string folder = Path.Combine(env.ContentRootPath, "wwwroot", "foodImages");
                Directory.CreateDirectory(folder);

                using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                {
                    dto.Image.CopyTo(stream);
                }
            }

            Food food = new Food();
            food.Name = dto.Name;
            food.Price = dto.Price;
            food.Description = dto.Description;
            food.ImageFilename = fileName;

            db.Food.Add(food);
            db.SaveChanges();

            return Ok(ResultHelper.Success(food));
        }

        [AllowAnonymous]
        [HttpGet("menu")]
        public IActionResult GetMenu()
        {
            var foodList = db.Food.ToList();
            return Ok(ResultHelper.Success(foodList));
        }
    }
}
