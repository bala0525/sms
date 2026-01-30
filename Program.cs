using Sms.Query;
using Sms.Mutation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

var corsPolicy = "_allowFrontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Next.js frontend
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

//// Add services
builder.Services.AddControllers();
//builder.Services.AddScoped<IAuthRepository, AuthRepository>();


// Register GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
        .AddType<DateTimeType>()
          .AddUploadType()
    .AddFiltering()
    .AddSorting()
    .AddAuthorization();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        var jwtSettings = builder.Configuration.GetSection("Jwt");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            )
        };
    });


var app = builder.Build();

// ✅ Middleware order matters
app.UseHttpsRedirection();
app.UseCors(corsPolicy);
app.UseAuthentication();// must be BEFORE UseAuthorization
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();


app.MapGraphQL("/graphql");  // endpoint

app.Run();
