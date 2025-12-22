using HatDinhDuong.API.Data;
using HatDinhDuong.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ================= DB =================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySql"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("MySql")
        )
    );
});

// ================= DI =================
builder.Services.AddScoped<IConnect, Connect>();
builder.Services.AddScoped<ICategoryServices, CategoryService>();
builder.Services.AddScoped<IProductServices, ProductService>();
// ================= Controllers =================
builder.Services.AddControllers();

// ================= Swagger =================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "HatDinhDuong.API",
        Version = "v1"
    });
});

var app = builder.Build();

// ================= Middleware =================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HatDinhDuong.API v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
