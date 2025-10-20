using RemoteChecker.RemoteArea;

var builder = WebApplication.CreateBuilder(args);

// 添加服务到容器
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// 注册RemoteAreaService
builder.Services.AddScoped<IRemoteAreaService, RemoteAreaService>();

// 添加CORS策略
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 配置HTTP请求管道
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// 启用CORS
app.UseCors("AllowAll");

// 启用路由
app.UseRouting();

// 映射控制器
app.MapControllers();

app.Run();