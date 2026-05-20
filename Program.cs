var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseDefaultFiles(); // Serves index.html from wwwroot
app.UseStaticFiles();  // Enables static file serving
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();