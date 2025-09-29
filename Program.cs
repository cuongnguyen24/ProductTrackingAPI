using ProductTrackingAPI.Services;
using ProductTrackingAPI.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure blockchain settings
builder.Services.Configure<BlockchainSettings>(
    builder.Configuration.GetSection(BlockchainSettings.SectionName));

// Add blockchain service
builder.Services.AddScoped<IBlockchainService, BlockchainService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Tracking API v1");
    c.RoutePrefix = string.Empty; // Đặt Swagger UI tại root URL
});

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
