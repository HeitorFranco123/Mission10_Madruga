
using Microsoft.AspNetCore.Mvc;
using System.Data.SQLite;

[ApiController]
[Route("api/[controller]")]
public class BowlersController : ControllerBase
{
    [HttpGet]
    public IActionResult GetBowlers()
    {
        var bowlers = new List<object>();

        using (var conn = new SQLiteConnection("Data Source=BowlingLeague.sqlite"))
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT BowlerFirstName, BowlerMiddleInit, BowlerLastName,
                       TeamName, BowlerAddress, BowlerCity, BowlerState,
                       BowlerZip, BowlerPhoneNumber
                FROM Bowlers b
                JOIN Teams t ON b.TeamID = t.TeamID
                WHERE TeamName IN ('Marlins','Sharks')
            ";

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    bowlers.Add(new {
                        first = reader["BowlerFirstName"],
                        middle = reader["BowlerMiddleInit"],
                        last = reader["BowlerLastName"],
                        team = reader["TeamName"],
                        address = reader["BowlerAddress"],
                        city = reader["BowlerCity"],
                        state = reader["BowlerState"],
                        zip = reader["BowlerZip"],
                        phone = reader["BowlerPhoneNumber"]
                    });
                }
            }
        }

        return Ok(bowlers);
    }
}
