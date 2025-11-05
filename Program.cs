using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register UserService
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure middleware pipeline in the correct order
app.UseMiddleware<ErrorHandlingMiddleware>();  // First: Handle any exceptions
app.UseMiddleware<AuthenticationMiddleware>();  // Second: Authenticate requests
app.UseMiddleware<LoggingMiddleware>();        // Third: Log request/response details

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
