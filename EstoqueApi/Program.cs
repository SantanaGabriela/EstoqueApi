using EstoqueApi.Data;
using EstoqueApi.Services.Products;
using Microsoft.EntityFrameworkCore;
using EstoqueApi.Services.Products;
using EstoqueApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductService, ProductService>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var serviceProvider = builder.Services.BuildServiceProvider();
var productService = serviceProvider.GetRequiredService<IProductService>();
await OrderCreatedConsumer.AddOrderCreatedConsumer(productService);

var app = builder.Build();

// Configure the HTTP request pipeline.cd 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
