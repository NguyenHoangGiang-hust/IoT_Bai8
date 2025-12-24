using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/devices")]
public class DevicesController : ControllerBase
{
    private readonly JsonDataService _json;

    public DevicesController(JsonDataService json)
    {
        _json = json;
    }

    // Lấy thông tin Device bằng phương thức GET
    [HttpGet]
    public IActionResult GetAll()
    {
        var devices = _json.Read<Device>("devices.json");
        var users = _json.Read<User>("users.json");

        var result = from d in devices
                     join u in users on d.user_id equals u.id
                     select new
                     {
                         d.id,
                         d.name,
                         d.device_key,
                         d.is_online,
                         // Mapping user_id của devices object với username của users object
                         username = u.username
                     };

        return Ok(result);
    }

    // Tìm kiếm thiết bị theo tên người tạo bằng api/devices/search?username=abc
    [HttpGet("search")]
    public IActionResult Search(string username)
    {
        var devices = _json.Read<Device>("devices.json");
        var users = _json.Read<User>("users.json");
        // Query tìm kiếm
        var result = from d in devices
                     join u in users on d.user_id equals u.id
                     where u.username.Contains(username)
                           && d.is_online == false
                     select d;

        return Ok(result);
    }

    // Tạo Device mới bằng phương thức POST
    [HttpPost]
    public IActionResult Create(Device device)
    {
        var devices = _json.Read<Device>("devices.json");
        device.id = devices.Count + 1;
        device.created_at = DateTime.Now;
        devices.Add(device);
        _json.Write("devices.json", devices);
        return Ok(device);
    }

    // Cập nhật device bằng phương thức PUT
    [HttpPut("{id}")]
    public IActionResult Update(int id, Device updatedDevice)
    {
        var devices = _json.Read<Device>("devices.json");
        // Kiểm tra device id có tồn tại hay không
        var device = devices.FirstOrDefault(d => d.id == id);

        if (device == null)
            return NotFound("Device not found");

        device.name = updatedDevice.name;
        device.device_key = updatedDevice.device_key;
        device.is_online = updatedDevice.is_online;
        device.user_id = updatedDevice.user_id;

        _json.Write("devices.json", devices);
        return Ok(device);
    }

    // Xóa device bằng phương thức DELETE api/devices/3
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var devices = _json.Read<Device>("devices.json");
        var device = devices.FirstOrDefault(d => d.id == id);
        // Kiểm tra device id có tồn tại hay không trước khi xóa
        if (device == null)
            return NotFound("Device not found");

        devices.Remove(device);
        _json.Write("devices.json", devices);
        return Ok("Device deleted");
    }
}
