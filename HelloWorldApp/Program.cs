var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


// app.MapGet("/", () => "Welcome to my ASP.NET Core App!");

app.UseStaticFiles();
app.MapFallbackToFile("index.html");


app.Run();
