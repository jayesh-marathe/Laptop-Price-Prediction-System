using Laptop_Price_Prediction_System.MLModel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

MLModelHelper.TrainModel("wwwroot/data/laptop.csv");

app.UseStaticFiles();
app.MapDefaultControllerRoute();

app.Run();
