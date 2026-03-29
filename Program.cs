//using MatriProfileService.Data;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();

//builder.Services.AddDbContext<MatriProfileDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("MatriProfileDb")));

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        var jwt = builder.Configuration.GetSection("Jwt");
//        var keyBytes = Encoding.UTF8.GetBytes(jwt["Key"]!);

//        options.TokenValidationParameters = new TokenValidationParameters
//            {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,

//            ValidIssuer = jwt["Issuer"],
//            ValidAudience = jwt["Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

//            ClockSkew = TimeSpan.FromMinutes(1)
//            };
//    });

//builder.Services.AddAuthorization();

//var app = builder.Build();

//app.UseSwagger();
//app.UseSwaggerUI();

////app.UseHttpsRedirection();

//app.MapControllers();

//app.Run();


using Azure.AI.OpenAI;
using MatriProfileService.Data;
using MatriProfileService.Options;
using MatriProfileService.Tools;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SemanticKernel;
using System.ClientModel;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<MatriProfileDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MatriProfileDb")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ? CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDevCors", policy =>
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
    );
});
builder.Services.Configure<AzureOpenAiOptions>(builder.Configuration.GetSection("AzureOpenAI"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");
        var keyBytes = Encoding.UTF8.GetBytes(jwt["Key"]!);

        options.TokenValidationParameters = new TokenValidationParameters
            {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ClockSkew = TimeSpan.FromMinutes(1)
            };
    });
builder.Services.Configure<AzureOpenAiOptions>(builder.Configuration.GetSection("AzureOpenAI"));
builder.Services.AddAuthorization();
builder.Services.AddSingleton(sp =>
{
    var kernelBuilder = Kernel.CreateBuilder();

    // Azure OpenAI (recommended for enterprise)
    kernelBuilder.AddAzureOpenAIChatCompletion(
        deploymentName: builder.Configuration["AzureOpenAI:Deployment"]!,
        endpoint: builder.Configuration["AzureOpenAI:Endpoint"]!,
        apiKey: builder.Configuration["AzureOpenAI:ApiKey"]!
    );

    // Register your tools (plugins)
    kernelBuilder.Plugins.AddFromType<UserTools>();
    kernelBuilder.Plugins.AddFromType<ProcurementTools>();

    return kernelBuilder.Build();
});
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// If you are using https, keep this ON
// app.UseHttpsRedirection();

// ? Order matters:
app.UseRouting();

app.UseCors("AngularDevCors");      // ? before auth

app.UseAuthentication();            // ? REQUIRED
app.UseAuthorization();             // ? REQUIRED

app.MapControllers();

app.Run();
