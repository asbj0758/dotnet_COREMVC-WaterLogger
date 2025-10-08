using System.Globalization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using WaterLogger.Models;

namespace WaterLogger.Pages;

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    private void InitializeDatabase()
{
    using (var connection = new SqliteConnection(_configuration.GetConnectionString("ConnectionString")))
    {
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS drinking_water (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Date TEXT NOT NULL,
                Quantity INTEGER NOT NULL
            )";
        
        command.ExecuteNonQuery();
    }
}

    public List<DrinkingWaterModel> Records { get; set; } = new List<DrinkingWaterModel>();

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet()
    {
        string dbPath = Path.GetFullPath("WaterLogger.db");
        Console.WriteLine($"Database file location: {dbPath}");
        InitializeDatabase();
        Records = GetAllRecords();
        ViewData["Total"] = Records.AsEnumerable().Sum(x => x.Quantity);
    }

    private List<DrinkingWaterModel> GetAllRecords()
    {
        using (var connection = new SqliteConnection(_configuration.GetConnectionString("ConnectionString")))
        {

            connection.Open();
            var tableCmd = connection.CreateCommand();
            tableCmd.CommandText =
                $"SELECT * FROM drinking_water ";

            var tableData = new List<DrinkingWaterModel>();
            SqliteDataReader reader = tableCmd.ExecuteReader();

            while (reader.Read())
            {
                tableData.Add(
                new DrinkingWaterModel
                {
                    Id = reader.GetInt32(0),
                    Date = DateTime.Parse(reader.GetString(1), CultureInfo.CurrentUICulture.DateTimeFormat),
                    Quantity = reader.GetInt32(2)
                }); ;
            }

            return tableData;
        }

    }
}
