using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/sensordata")]
public class SensorDataController : ControllerBase
{
    private readonly JsonDataService _json;

    public SensorDataController(JsonDataService json)
    {
        _json = json;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var data = _json.Read<SensorData>("sensordata.json");
        var devices = _json.Read<Device>("devices.json");

        var result = from s in data
                     join d in devices on s.device_id equals d.id
                     select new
                     {
                         s.id,
                         device_name = d.name,
                         s.type,
                         s.value,
                         s.received_at
                     };

        return Ok(result);
    }

    // Hàm trả về dữ liệu theo tên thiết bị, trả về dữ liệu trong thời gian gần nhất tính theo giây.
    // api/sensordata/filter?deviceName=ESP32&seconds=60
    [HttpGet("filter")]
    public IActionResult Filter(string deviceName, int seconds)
    {
        var time = DateTime.Now.AddSeconds(-seconds);
        var data = _json.Read<SensorData>("sensordata.json");
        var devices = _json.Read<Device>("devices.json");
        // Query truy vấn dữ liệu
        var result = from s in data
                     join d in devices on s.device_id equals d.id
                     where d.name == deviceName && s.received_at >= time
                     select s;

        return Ok(result);
    }

    // Tạo sensor mới bằng phương thức POST
    [HttpPost]
    public IActionResult Create(SensorData sensor)
    {
        var data = _json.Read<SensorData>("sensordata.json");
        sensor.id = data.Count + 1;
        sensor.received_at = DateTime.Now;
        data.Add(sensor);
        _json.Write("sensordata.json", data);
        return Ok(sensor);
    }

    // Cập nhật thông tin của sensor bằng PUT api/sensordata/2
    [HttpPut("{id}")]
    public IActionResult Update(int id, SensorData updatedData)
    {
        var data = _json.Read<SensorData>("sensordata.json");
        var sensor = data.FirstOrDefault(s => s.id == id);
        // Kiểm tra sensor id có tồn tại hay không
        if (sensor == null)
            return NotFound("Sensor data not found");

        sensor.device_id = updatedData.device_id;
        sensor.type = updatedData.type;
        sensor.value = updatedData.value;
        sensor.received_at = DateTime.Now;

        _json.Write("sensordata.json", data);
        return Ok(sensor);
    }

    // DELETE api/sensordata/2
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = _json.Read<SensorData>("sensordata.json");
        var sensor = data.FirstOrDefault(s => s.id == id);

        if (sensor == null)
            return NotFound("Sensor data not found");

        data.Remove(sensor);
        _json.Write("sensordata.json", data);
        return Ok("Sensor data deleted");
    }
}
