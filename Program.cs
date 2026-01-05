using backend.Api;
using backend.Auth;
using backend.Data;
using backend.Errors;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
       policy =>
       {
           policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
       });
});
builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("Default"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Default"))
    )
    .UseSnakeCaseNamingConvention();
});


var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseExceptionHandler(errApp =>
{
    errApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = feature?.Error;
        string? errorMessage = exception?.Message;
        if (exception?.InnerException != null)
            errorMessage += Environment.NewLine + exception.InnerException.Message;

        var devError = errorMessage ?? "Erro desconhecido";
        var errorResponse = ErrorResponse.From(
            "Ocorreu um erro interno no servidor.",
            app.Environment.IsDevelopment() ? devError : "Houve uma exceção ao realizar operação."
        );

        await context.Response.WriteAsJsonAsync(errorResponse);
    });
});

app.UseAuthentication();
app.UseAuthorization();
app.MapAuthRoutes();
app.MapUserRoutes();
app.Run();
