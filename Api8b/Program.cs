using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Api8b.Data;
using NETCore.MailKit.Extensions;
using NETCore.MailKit.Core;
using System.Threading.Tasks; 
using MailKit.Security; 
using Microsoft.Extensions.Options;
using Api8b.Services;
using Api8b.Interfaces; 



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<IEpisodeService, EpisodeService>();





builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("MiPoliticaCORS",
        policy =>
        {
            policy.AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod();
        });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var configuration = builder.Configuration;
    string connectionString = configuration.GetSection("ConnectionStrings")["DefaultConnection"];
    options.UseSqlServer(connectionString);
});


var app = builder.Build();

if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("MiPoliticaCORS");

app.MapControllers();

app.Run();
