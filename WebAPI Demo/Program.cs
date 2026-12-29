var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 2. AddControllers 會在容器中註冊依賴服務, 讓控制器使用
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

// 1. 映射控制器 - 將HTTP請求 (來自ShirtController.cs) 映射到 控制器-Controller
app.MapControllers();

app.Run();