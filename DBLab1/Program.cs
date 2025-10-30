using DBLab1.Data;
using DBLab1.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped(sp =>
{
    var connString = builder.Configuration.GetConnectionString("LibraryDB");
    return new SqlDbContext(connString);
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();