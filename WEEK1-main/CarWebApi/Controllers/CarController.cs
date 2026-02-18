using CarProject.Application.Implementation;
using CarProject.Application.Interface;
using Microsoft.AspNetCore.Mvc;
using CarProject.Application.Dtos.Requests;
using CarProject.Application.Dtos.Responses;



namespace CarWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarController : ControllerBase
    {
        private readonly ILogger<CarController> _logger;
        private readonly ICarService _carService;
        public CarController(ILogger<CarController> logger, ICarService carService)
        {
            _logger = logger;
            _carService = carService;
        }


        [HttpPost("create-a-brand-new-car")]
        public IActionResult CreateBrandNewCar(CreateCarDto createCarDto)
        {
            var newCarResponse = _carService.CreateCar(createCarDto);

            return Ok(newCarResponse);
        }



        [HttpGet("get-all-cars")]
        public IActionResult GetAllCars()
        {
            var cars = _carService.GetAllCars();
            return Ok(cars);
        }

        [HttpPatch("patch-car/{id}")]
        public IActionResult PatchCar(int id, PatchCarDto patchCarDto)
        {
            var patchedCar = _carService.PatchCar(id, patchCarDto);
            if (patchedCar == null)
                return NotFound(new { Message = $"Car with ID {id} not found" });

            return Ok(patchedCar);
        }

        [HttpPut("update-car/{id}")]
        public IActionResult UpdateCar(int id, UpdateCarDto updateCarDto)
        {
            var updatedCar = _carService.UpdateCar(id, updateCarDto);
            if (updatedCar == null)
                return NotFound(new { Message = $"Car with ID {id} not found" });

            return Ok(updatedCar);
        }


        [HttpDelete("delete-car/{id}")]
        public IActionResult DeleteCar(int id)
        {
            var success = _carService.DeleteCar(id);
            if (!success)
                return NotFound(new { Message = $"Car with ID {id} not found" });

            return Ok(new { IsSuccess = true, Message = "Car deleted successfully" });
        }


    }


    
}