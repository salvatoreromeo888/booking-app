using BookingApplication1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using System.Security.Claims;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly Db _db;

    public BookingsController(Db db)
    {
        _db = db;
    }

    [HttpGet("slots")]
    public async Task<IActionResult> GetSlots([FromQuery] string date)
    {
        var start = new TimeSpan(8, 0, 0);
        var end = new TimeSpan(20, 0, 0);

        using var conn = _db.GetConnection();
        await conn.OpenAsync();

        var cmd = new MySqlCommand(
            "SELECT start_time FROM bookings WHERE date = @date",
            conn
        );

        cmd.Parameters.AddWithValue("@date", date);

        var reader = await cmd.ExecuteReaderAsync();

        var occupied = new HashSet<string>();

        while (await reader.ReadAsync())
        {
            var t = TimeSpan.Parse(reader["start_time"].ToString());
            occupied.Add(t.ToString(@"hh\:mm"));
        }

        reader.Close();

        var slots = new List<object>();

        while (start < end)
        {
            var next = start.Add(TimeSpan.FromMinutes(30));
            var key = start.ToString(@"hh\:mm");

            slots.Add(new
            {
                time = $"{start:hh\\:mm} - {next:hh\\:mm}",
                value = key,
                available = !occupied.Contains(key)
            });

            start = next;
        }

        return Ok(slots);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking(CreateBookingRequest request)
    {
        using var conn = _db.GetConnection();
        await conn.OpenAsync();

        var email = User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized();

        var start = TimeSpan.Parse(request.StartTime);

        var check = new MySqlCommand(
            "SELECT COUNT(*) FROM bookings WHERE date = @date AND start_time = @start",
            conn
        );

        check.Parameters.AddWithValue("@date", request.Date);
        check.Parameters.AddWithValue("@start", start);

        var exists = Convert.ToInt32(await check.ExecuteScalarAsync());

        if (exists > 0)
        {
            return BadRequest("Slot già prenotato");
        }

        var cmdUser = new MySqlCommand(
            "SELECT id FROM users WHERE email = @Email",
            conn
        );

        cmdUser.Parameters.AddWithValue("@Email", email);

        var userIdObj = await cmdUser.ExecuteScalarAsync();

        int userId;

        if (userIdObj == null)
        {
            return BadRequest("Utente non trovato");
        }

        userId = Convert.ToInt32(userIdObj);

        var end = start.Add(TimeSpan.FromMinutes(30));

        var insert = new MySqlCommand(
            "INSERT INTO bookings (user_id, date, start_time, end_time) VALUES (@user_id, @date, @start, @end)",
            conn
        );

        insert.Parameters.AddWithValue("@user_id", userId);
        insert.Parameters.AddWithValue("@date", request.Date);
        insert.Parameters.AddWithValue("@start", start);
        insert.Parameters.AddWithValue("@end", end);

        await insert.ExecuteNonQueryAsync();

        return Ok("Prenotazione creata");
    }
}

public class CreateBookingRequest
{
    public string Date { get; set; }
    public string StartTime { get; set; }
}