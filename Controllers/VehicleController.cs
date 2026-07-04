using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApi.DTOs.Vehicle;
using MyApi.Services;
using System.Security.Claims;

namespace MyApi.Controllers;

[ApiController]
[Route("vbs")]
public class VehicleController : ControllerBase
{
    private readonly VehicleService _vehicleService;

    public VehicleController(VehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    // =========================
    // CREATE
    // POST /vbs/create-vehicle
    // =========================
    [Authorize]
    [HttpPost("create-vehicle")]
    public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleRequest request)
    {
        try
        {
            var createdBy = User.FindFirst("OfficerName")?.Value ?? "system";

            var result = await _vehicleService.CreateVehicleAsync(request, createdBy);

            var response = new VehicleApiResponse
            {
                StatusCode = result.StatusCode,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = result.Message
            };

            return result.StatusCode switch
            {
                201 => StatusCode(201, response),
                400 => BadRequest(response),
                409 => Conflict(response),
                _ => StatusCode(500, new VehicleApiResponse
                {
                    StatusCode = 500,
                    ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    Message = "เกิดข้อผิดพลาดที่ไม่คาดคิด"
                })
            };
        }
        catch (Exception ex)
        {
            return StatusCode(500, new VehicleApiResponse
            {
                StatusCode = 500,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = ex.Message
            });
        }
    }

    // =========================
    // GET
    // GET /vbs/get-vehicle
    // =========================
    [Authorize]
    [HttpGet("get-vehicle")]
    public async Task<IActionResult> GetVehicle(
        [FromQuery] string? criteria,
        [FromQuery] string? keyword,
        [FromQuery] string? sortby,
        [FromQuery] string? sort,
        [FromQuery] bool? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var request = new GetVehicleRequest
            {
                Criteria = criteria,
                Keyword = keyword,
                SortBy = sortby,
                Sort = sort,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _vehicleService.GetVehiclesAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new VehicleApiResponse
            {
                StatusCode = 500,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = ex.Message
            });
        }
    }

    // =========================
    // UPDATE
    // PUT /vbs/{id}
    // =========================
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateVehicle(string id, [FromBody] UpdateVehicleRequest request)
    {
        try
        {
            var updatedBy = User.FindFirst("OfficerName")?.Value ?? "system";

            var result = await _vehicleService.UpdateVehicleAsync(id, request, updatedBy);

            var response = new VehicleApiResponse
            {
                StatusCode = result.StatusCode,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = result.Message
            };

            return result.StatusCode switch
            {
                201 => StatusCode(201, response),
                400 => BadRequest(response),
                404 => NotFound(response),
                409 => Conflict(response),
                _ => StatusCode(500, new VehicleApiResponse
                {
                    StatusCode = 500,
                    ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    Message = "เกิดข้อผิดพลาดที่ไม่คาดคิด"
                })
            };
        }
        catch (Exception ex)
        {
            return StatusCode(500, new VehicleApiResponse
            {
                StatusCode = 500,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = ex.Message
            });
        }
    }

    // =========================
    // DELETE
    
    // DELETE /vbs/{id}
    // =========================
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVehicle(string id)
    {
        try
        {
            var updatedBy = User.FindFirst("OfficerName")?.Value ?? "system";

            var result = await _vehicleService.DeleteVehicleAsync(id, updatedBy);

            var response = new VehicleApiResponse
            {
                StatusCode = result.StatusCode,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = result.Message
            };

            return result.StatusCode switch
            {
                201 => StatusCode(201, response),
                400 => BadRequest(response),
                404 => NotFound(response),
                _ => StatusCode(500, new VehicleApiResponse
                {
                    StatusCode = 500,
                    ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    Message = "เกิดข้อผิดพลาดที่ไม่คาดคิด"
                })
            };
        }
        catch (Exception ex)
        {
            return StatusCode(500, new VehicleApiResponse
            {
                StatusCode = 500,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = ex.Message
            });
        }
    }
}