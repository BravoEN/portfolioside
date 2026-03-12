var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// MVC views (existing controllers) and API controllers
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// serve React build and static files from wwwroot
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// map API controllers first
app.MapControllers();

// keep existing MVC route if you still want server-rendered pages
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// fallback to React app for any other requests (client-side routing)
app.MapFallbackToFile("index.html");

app.Run();
