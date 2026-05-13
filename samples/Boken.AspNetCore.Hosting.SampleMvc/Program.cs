using Boken.AspNetCore.Hosting.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBokenHosting(builder.Configuration);

builder.Services.AddControllersWithViews();

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

var app = builder.Build();

app.UseBokenHosting();

app.Use(async (context, next) =>
{
    if (string.IsNullOrEmpty(context.Request.PathBase) &&
        !context.Request.Path.StartsWithSegments("/hosting-sample"))
    {
        context.Response.Redirect("/hosting-sample" + context.Request.Path + context.Request.QueryString);
        return;
    }

    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/home/error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();