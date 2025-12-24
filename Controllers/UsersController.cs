using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly JsonDataService _json;

    public UsersController(JsonDataService json)
    {
        _json = json;
    }

    // API đọc thông tin Users sử dụng phương thức GET
    [HttpGet]
    public IActionResult GetAll()
        => Ok(_json.Read<User>("users.json"));

    // Tạo user mới với phương thức POST
    [HttpPost]
    public IActionResult Create(User user)
    {
        var users = _json.Read<User>("users.json");
        user.id = users.Count + 1;
        user.created_at = DateTime.Now;
        users.Add(user);
        _json.Write("users.json", users);
        return Ok(user);
    }

    // Cập nhật thông tin User bằng phương thức PUT
    [HttpPut("{id}")]
    public IActionResult Update(int id, User updatedUser)
    {
        var users = _json.Read<User>("users.json");
        var user = users.FirstOrDefault(u => u.id == id);

        if (user == null)
            return NotFound("User not found");

        user.username = updatedUser.username;
        user.password = updatedUser.password;
        user.email = updatedUser.email;

        _json.Write("users.json", users);
        return Ok(user);
    }

    // Xóa user bằng phương thức DELETE
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var users = _json.Read<User>("users.json");
        var user = users.FirstOrDefault(u => u.id == id);

        if (user == null)
            return NotFound("User not found");

        users.Remove(user);
        _json.Write("users.json", users);
        return Ok("User deleted");
    }
}
