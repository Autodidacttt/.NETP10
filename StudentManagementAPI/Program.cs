using StudentManagementAPI.Middleware;
using StudentManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Register Services (Dependency Injection) ----------
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentService, StudentService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Student Management API", Version = "v1" });
});

var app = builder.Build();

// ---------- Configure HTTP Request Pipeline (Middleware) ----------
app.UseGlobalExceptionHandler();   // 1. custom exception middleware
app.UseRequestLogging();           // 2. custom logging middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();              // 3. swagger JSON
    app.UseSwaggerUI();            // 4. swagger UI at /swagger
}

app.UseAuthorization();

// Inline middleware example (adds a custom header to every response)
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Developed-By"] = "Rishi Mahara (92420103005)";
    await next();
});

app.MapControllers();

// Minimal endpoint to test the exception middleware
app.MapGet("/api/error-test", () =>
{
    throw new InvalidOperationException("Test exception from /api/error-test");
});

app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
