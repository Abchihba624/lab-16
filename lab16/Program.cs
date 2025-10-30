var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

app.MapGet("/", async context =>
{
    await context.Response.SendFileAsync("Pages/index.html");
});

app.Run();
