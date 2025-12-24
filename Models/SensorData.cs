public class SensorData
{
    public int id { get; set; }
    public int device_id { get; set; }
    public string type { get; set; } = "";
    public double value { get; set; }
    public DateTime? received_at { get; set; }
}
