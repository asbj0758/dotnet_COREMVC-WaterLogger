
/*
1. Follow the Razor Project Tutorial in the link provided, creating a list of steps with notes you think are important.
2. Recreate the project, with a different business case. Track something different and use different styling. Time to be creative!!
3. Add error handling to all your operations. You can test this by deleting the table and trying any of the CRUD operations to see what happens.
*/


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
