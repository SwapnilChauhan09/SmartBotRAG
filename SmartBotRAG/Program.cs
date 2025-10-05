using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartBotRAG.Api.Application.Services;
using SmartBotRAG.Api.DataAccess.Context;
using SmartBotRAG.Api.DataAccess.Repositories;
using SmartBotRAG.Api.Host.Api.Swagger;
using System.Text;
using UglyToad.PdfPig.Graphics.Operations.SpecialGraphicsState;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=rag_poc.db";
builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseSqlite(conn));

builder.Services.AddScoped<IKnowledgeRepository, KnowledgeRepository>();
builder.Services.AddSingleton<IDocumentStorage>(sp => new LocalBlobStorage("./blobs"));
builder.Services.AddScoped<IDocumentProcessor, PdfDocumentProcessor>();
builder.Services.AddScoped<IOpenAiService, OpenAiService>();
builder.Services.AddScoped<RagService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
    };
});


builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "RAG-PoC", Version = "v1" });
    c.OperationFilter<FileUploadOperationFilter>(); // Add this line
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = ""
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.ReportApiVersions = true;
   });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    if (!db.KnowledgeItems.Any())
    {
        db.KnowledgeItems.AddRange(new[] {
            new SmartBotRAG.Api.Contracts.Models.KnowledgeItem { Key = "leave_policy", Title = "Leave Policy", Content = "Employees are entitled to 20 days of annual leave.", Role = "HR" },
            new SmartBotRAG.Api.Contracts.Models.KnowledgeItem { Key = "it_reset_pw", Title = "Reset Password", Content = "To reset your password, visit https://intranet/reset and follow instructions.", Role = "IT" }
        });
        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
