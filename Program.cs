using CitizenAPI.Services;

var builder = WebApplication.CreateBuilder(args);

//Registrar servicios
builder.Services.AddControllers();
builder.Services.AddScoped<CitizenService>();

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//Swagger siempre activo
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();