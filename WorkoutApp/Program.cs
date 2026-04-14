using Microsoft.EntityFrameworkCore;
using WorkoutApp.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<WorkoutContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("WorkoutContext") ?? throw new InvalidOperationException("Connection string 'WorkoutContext' not found.")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();