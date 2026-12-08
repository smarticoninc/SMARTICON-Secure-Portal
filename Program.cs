
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Serve index.html as the default page
app.UseDefaultFiles();
app.UseStaticFiles();

// Basic health-check endpoint
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    application = "SMARTICON Files"
}));

app.Run();
