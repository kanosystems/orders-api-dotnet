// Deliberately vulnerable test application for security scanners. Do not deploy.
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var connectionString = builder.Configuration.GetConnectionString("Orders") ?? "";

// SQL injection: the customer name goes straight into the query
app.MapGet("/orders", (string customer) =>
{
    using var conn = new SqlConnection(connectionString);
    conn.Open();
    using var cmd = new SqlCommand("SELECT id, total FROM orders WHERE customer = '" + customer + "'", conn);
    using var reader = cmd.ExecuteReader();
    var rows = new List<object>();
    while (reader.Read()) rows.Add(new { id = reader.GetInt32(0), total = reader.GetDecimal(1) });
    return Results.Ok(rows);
});

// Insecure deserialization: any .NET type named in the body is created
app.MapPost("/orders/import", async (HttpRequest req) =>
{
    using var body = new StreamReader(req.Body);
    var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
    var order = JsonConvert.DeserializeObject(await body.ReadToEndAsync(), settings);
    return Results.Ok(order);
});

// Command injection: the file name is passed to a shell
app.MapGet("/reports/{name}", (string name) =>
{
    var p = Process.Start(new ProcessStartInfo("/bin/sh", "-c \"cat /reports/" + name + "\"") { RedirectStandardOutput = true });
    return Results.Text(p!.StandardOutput.ReadToEnd());
});

// Weak hashing: MD5 for passwords
app.MapPost("/users/hash", (string password) =>
    Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(password))));

app.Run();
