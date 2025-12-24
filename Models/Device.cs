public class Device
{
    public int id { get; set; }
    public int user_id { get; set; }
    public string name { get; set; } = "";
    public string device_key { get; set; } = "";
    public bool is_online { get; set; }
    public DateTime? created_at { get; set; }
}
