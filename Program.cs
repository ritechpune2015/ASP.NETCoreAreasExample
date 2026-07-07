var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();


//app.MapAreaControllerRoute("sales", "SalesArea", "SalesArea/{controller=SalesHome}/{action=Index}");

//app.MapAreaControllerRoute("purchase", "PurchaseArea", "PurchaseArea/{controller=PurchaseHome}/{action=Index}");

//app.MapAreaControllerRoute("marketing", "MarketingArea", "MarketingArea/{controller=MarketingHome}/{action=Index}");

// if first string exists as a area.

app.MapControllerRoute("area","{area:exists}/{controller=Home}/{action=Index}");


// {controller=Home}/{action=index}/{id?}
app.MapDefaultControllerRoute();
app.Run();
