using CompanyEmployees.Contracts;
using CompanyEmployees.Extensions;
using CompanyEmployees.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.ConfigureSqlContext(builder.Configuration);

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();