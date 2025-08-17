using ProductManagement.Services;
using ProductManagement.Middleware;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IProductService, ProductService>();

var app = builder.Build();


app.UseStaticFiles(); 
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<RoutingMiddleware>();

app.Run();