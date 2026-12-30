using Microsoft.EntityFrameworkCore;
using WebAPI_Demo.Data;

var builder = WebApplication.CreateBuilder(args);

// 3. 註冊資料庫
builder.Services.AddDbContext<ApplicationDbContext>((options) =>
{
    // 3.1 builder.Configuration 是用來抓到 appsetting.json的「連接字符串的 Value」
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShirtStoreManagement"));
});

// Add services to the container.
// 2. AddControllers 會在容器中註冊依賴服務, 讓控制器使用
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

// 1. 映射控制器 - 將HTTP請求 (來自ShirtController.cs) 映射到 控制器-Controller
app.MapControllers();

app.Run();