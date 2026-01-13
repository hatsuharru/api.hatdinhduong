using HatDinhDuong.API.Data;
using HatDinhDuong.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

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
builder.Services.AddScoped<ICateproServices, CateproServices>();
builder.Services.AddScoped<IBillService, BillService>();
builder.Services.AddScoped<IBillDetailService, BillDetailService>();

// ================= Controllers =================
// Configure JSON to ignore reference cycles (prevents schema/runtime issues for circular navigation)
builder.Services.AddControllers()
       .AddJsonOptions(o =>
       {
           o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
           o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
       });

// ================= Swagger =================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // avoid duplicate schema names by using the full type name
    c.CustomSchemaIds(type => type.FullName ?? type.Name);

    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "HatDinhDuong.API",
        Version = "v1"
    });
});

var app = builder.Build();

// ================= Middleware =================
if (app.Environment.IsDevelopment())
{
    // show detailed exceptions in development
    app.UseDeveloperExceptionPage();

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HatDinhDuong.API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();