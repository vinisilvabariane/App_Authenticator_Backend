using backend.Data;
using backend.Dtos.Auth;
using backend.Errors;
using backend.Validations.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Api;

public static class AuthRoutes
{
    public static RouteGroupBuilder MapAuthRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("auth")
            .WithOpenApi();

        group.MapPost("", async (AppDbContext context, [FromBody] LoginRequest request) =>
        {
            var validator = new AuthValidator();
            var validatorResults = validator.Validate(request);

            if (!validatorResults.IsValid)
                return Results.BadRequest(ErrorResponse.From("Erro ao validar a autenticação", validatorResults.Errors));

            var user = await context.Users
                .Where(u => u.Registration == request.Registration)
                .FirstOrDefaultAsync();

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return Results.BadRequest(ErrorResponse.From("Credenciais inválidas", "Matrícula ou senha incorretas"));
            }
            return Results.Ok(user);
        });

        return group;
    }
}