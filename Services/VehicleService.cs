using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs.Vehicle;
using MyApi.Models;

namespace MyApi.Services;

public class VehicleService
{
    private readonly AppDbContext _context;

    public VehicleService(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // CREATE
    // =========================
    public async Task<(int StatusCode, string Message)> CreateVehicleAsync(CreateVehicleRequest request, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(request.VehicleName) ||
            string.IsNullOrWhiteSpace(request.Brand) ||
            !request.Status.HasValue)
        {
            return (404, "กรุณากรอกข้อมูลให้ครบถ้วน");
        }

        var isDuplicate = await _context.Vehicles.AnyAsync(x =>
            x.VehicleName == request.VehicleName &&
            x.VehicleBrand == request.Brand &&
            !x.IsDelete);

        if (isDuplicate)
        {
            return (409, "มีข้อมูลรถในระบบแล้ว");
        }

        var lastVehicle = await _context.Vehicles
            .OrderByDescending(x => x.VehicleId)
            .FirstOrDefaultAsync();

        string newVehicleId = GenerateNextVehicleId(lastVehicle?.VehicleId);

        var now = DateTime.Now;

        var vehicle = new Vehicle
        {
            VehicleId = newVehicleId,
            VehicleName = request.VehicleName.Trim(),
            VehicleBrand = request.Brand.Trim(),
            VehicleStatus = request.Status.Value ? "ใช้งาน" : "ไม่ใช้งาน",
            ActiveStatus = request.Status.Value,
            IsDelete = false,

            CreatedBy = createdBy,
            CreatedDate = now,

        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return (201, "บันทึกข้อมูลสำเร็จ");
    }

    // =========================
    // GET
    // =========================
    public async Task<GetVehicleResponse> GetVehiclesAsync(GetVehicleRequest request)
    {
        int page = request.Page < 1 ? 1 : request.Page;
        int pageSize = request.PageSize > 100 ? 100 : request.PageSize;
        if (pageSize < 1) pageSize = 20;

        IQueryable<Vehicle> query = _context.Vehicles
            .Where(x => !x.IsDelete);

        // filter status
        if (request.Status.HasValue)
        {
            query = query.Where(x => x.ActiveStatus == request.Status.Value);
        }

        // filter criteria + keyword
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(request.Criteria) &&
                request.Criteria.Trim().ToLower() == "brand")
            {
                query = query.Where(x => x.VehicleBrand != null &&
                                         x.VehicleBrand.ToLower().Contains(keyword));
            }
            else
            {
                // ถ้าไม่ส่ง criteria มา จะ default ค้นที่ชื่อรถ
                query = query.Where(x => x.VehicleName != null &&
                                         x.VehicleName.ToLower().Contains(keyword));
            }
        }

        // sort
        var sortBy = string.IsNullOrWhiteSpace(request.SortBy)
            ? "name"
            : request.SortBy.Trim().ToLower();

        var sort = string.IsNullOrWhiteSpace(request.Sort)
            ? "asc"
            : request.Sort.Trim().ToLower();

        query = (sortBy, sort) switch
        {
            ("brand", "desc") => query.OrderByDescending(x => x.VehicleBrand),
            ("brand", _) => query.OrderBy(x => x.VehicleBrand),
            ("name", "desc") => query.OrderByDescending(x => x.VehicleName),
            _ => query.OrderBy(x => x.VehicleName)
        };

        int totalItem = await query.CountAsync();

        var vehicles = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var responseItems = vehicles.Select(x => new VehicleListItemDto
        {
            VehicleId = x.VehicleId,
            VehicleName = x.VehicleName ?? "",
            Brand = x.VehicleBrand ?? "",
            Status = x.ActiveStatus ? "ใช้งาน" : "ไม่ใช้งาน",
            CreateDate = x.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss"),
            CreateBy = x.CreatedBy ?? "-",
            UpdateDate = x.UpdatedDate.HasValue
                ? x.UpdatedDate.Value.ToString("dd/MM/yyyy HH:mm:ss")
                : "-",
            UpdateBy = string.IsNullOrWhiteSpace(x.UpdatedBy)
                ? "-"
                : x.UpdatedBy!
        }).ToList();

        return new GetVehicleResponse
        {
            StatusCode = 200,
            ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
            Response = responseItems,
            Page = page,
            PageSize = pageSize,
            TotalItem = totalItem
        };
    }

    // =========================
    // UPDATE
    // =========================
    public async Task<(int StatusCode, string Message)> UpdateVehicleAsync(string id, UpdateVehicleRequest request, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return (400, "กรุณาเลือกข้อมูลที่ต้องการแก้ไข");
        }

        if (string.IsNullOrWhiteSpace(request.VehicleName) ||
            string.IsNullOrWhiteSpace(request.Brand))
        {
            return (404, "กรุณากรอกข้อมูลให้ครบถ้วน");
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(x => x.VehicleId == id && !x.IsDelete);

        if (vehicle == null)
        {
            return (404, "ไม่พบข้อมูลที่ต้องการแก้ไข");
        }

        var isDuplicate = await _context.Vehicles.AnyAsync(x =>
            x.VehicleId != id &&
            x.VehicleName == request.VehicleName &&
            x.VehicleBrand == request.Brand &&
            !x.IsDelete);

        if (isDuplicate)
        {
            return (409, "มีข้อมูลรถในระบบแล้ว");
        }

        vehicle.VehicleName = request.VehicleName.Trim();
        vehicle.VehicleBrand = request.Brand.Trim();
        vehicle.ActiveStatus = request.Status;
        vehicle.VehicleStatus = request.Status ? "ใช้งาน" : "ไม่ใช้งาน";
        vehicle.UpdatedBy = updatedBy;
        vehicle.UpdatedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return (201, "บันทึกข้อมูลสำเร็จ");
    }

    // =========================
    // DELETE
    // =========================
    
    public async Task<(int StatusCode, string Message)> DeleteVehicleAsync(string id, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return (400, "กรุณาเลือกข้อมูลที่ต้องการลบ");
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(x => x.VehicleId == id && !x.IsDelete);

        if (vehicle == null)
        {
            return (404, "ไม่พบข้อมูลที่ต้องการแก้ไข");
        }

        vehicle.IsDelete = true;
        vehicle.UpdatedBy = updatedBy;
        vehicle.UpdatedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return (201, "ลบข้อมูลสำเร็จ");
    }

    // =========================
    // PRIVATE
    // =========================
    private string GenerateNextVehicleId(string? lastVehicleId)
    {
        if (string.IsNullOrWhiteSpace(lastVehicleId))
            return "VH0001";

        var numberPart = new string(lastVehicleId.Where(char.IsDigit).ToArray());

        if (!int.TryParse(numberPart, out int lastNumber))
            return "VH0001";

        int nextNumber = lastNumber + 1;
        return $"VH{nextNumber:D4}";
    }
}