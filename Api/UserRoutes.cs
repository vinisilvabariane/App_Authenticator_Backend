using backend.Data;
using backend.Dtos.Users;
using backend.Entities;
using backend.Errors;
using backend.Validations.User;
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Api;

public static class UserRoutes
{
    public static RouteGroupBuilder MapUserRoutes(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("users")
            .RequireAuthorization()
            .WithOpenApi();


        group.MapGet("", async (AppDbContext context) =>
        {
            var users = await context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Registration,
                    u.Email,
                    u.Permission
                })
                .AsNoTracking()
                .ToListAsync();
            return Results.Ok(users);
        });


        group.MapGet("{id}", async (AppDbContext context, int id) =>
        {
            var user = await context.Users.FindAsync(id);
            if (user is null)
                return Results.NotFound();
            var result = new
            {
                user.Id,
                user.Name,
                user.Registration,
                user.Email,
                user.Permission
            };
            return Results.Ok(result);
        });


        group.MapPost("", async (AppDbContext context, [FromBody] UserDto dto) =>
        {
            var validator = new UserValidator();
            var validationResult = validator.Validate(dto);
            if (!validationResult.IsValid)
                return Results.BadRequest(ErrorResponse.From("Erro de validação", validationResult.Errors));
            var existingUser = await context.Users
                .Where(u => u.Registration == dto.Registration || u.Email == dto.Email)
                .FirstOrDefaultAsync();
            if (existingUser != null)
            {
                var errors = new List<string>();
                if (existingUser.Registration == dto.Registration)
                    errors.Add("Matrícula já cadastrada");
                if (existingUser.Email == dto.Email)
                    errors.Add("Email já cadastrado");
                return Results.BadRequest(ErrorResponse.From("Erro ao criar usuário", "Não foi possível criar um novo usuário"));
            }
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User
            {
                Name = dto.Name,
                Registration = dto.Registration,
                Email = dto.Email,
                Password = hashedPassword,
                Permission = dto.Permission
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            var result = new
            {
                user.Id,
                user.Name,
                user.Registration,
                user.Email,
                user.Permission
            };
            return Results.Created($"/users/{user.Id}", result);
        });


        group.MapPatch("{id}", async (AppDbContext context, int id, [FromBody] UpdateUserDto dto) =>
        {
            var user = await context.Users.FindAsync(id);
            if (user is null)
                return Results.NotFound(ErrorResponse.From("Usuário não encontrado", $"Não foi possível editar o usuário com ID {id}"));

            var validator = new UpdateUserValidator();
            var validationResult = validator.Validate(dto);

            if (!validationResult.IsValid)
                return Results.BadRequest(ErrorResponse.From("Erro na validação", validationResult.Errors));

            var existingUser = await context.Users
                .Where(u => u.Id != id && (u.Registration == dto.Registration))
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                var errors = new List<string>();
                if (existingUser.Registration == dto.Registration)
                    errors.Add("Matrícula já está em uso por outro usuário");
                if (existingUser.Email == dto.Email)
                    errors.Add("Email já está em uso por outro usuário");
                return Results.BadRequest(ErrorResponse.From("Erro ao atualizar usuário", "Não foi possível atualizar os dados do usuário"));
            }

            user.Name = dto.Name;
            user.Registration = dto.Registration;
            user.Email = dto.Email;
            user.Permission = dto.Permission;

            await context.SaveChangesAsync();

            var result = new
            {
                user.Id,
                user.Name,
                user.Registration,
                user.Email,
                user.Permission
            };

            return Results.Ok(user);
        });


        group.MapPut("{id}", async (AppDbContext context, int id, [FromBody] UserDto dto) =>
        {
            var user = await context.Users.FindAsync(id);
            if (user is null)
                return Results.NotFound(ErrorResponse.From("Usuário não encontrado", $"Não foi possível editar o usuário com ID {id}"));

            var validator = new UserValidator();
            var validationResult = validator.Validate(dto);

            if (!validationResult.IsValid)
                return Results.BadRequest(ErrorResponse.From("Erro de validação", validationResult.Errors));

            var existingUser = await context.Users
                .Where(u => u.Id != id && (u.Registration == dto.Registration || u.Email == dto.Email))
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                var errors = new List<string>();
                if (existingUser.Registration == dto.Registration)
                    errors.Add("Matrícula já está em uso por outro usuário");
                if (existingUser.Email == dto.Email)
                    errors.Add("Email já está em uso por outro usuário");

                return Results.BadRequest(ErrorResponse.From("Erro ao atualizar usuário", "Não foi possível atualizar os dados do usuário"));
            }

            user.Name = dto.Name;
            user.Registration = dto.Registration;
            user.Email = dto.Email;
            user.Permission = dto.Permission;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            context.Users.Update(user);

            await context.SaveChangesAsync();
            var result = new
            {
                user.Id,
                user.Name,
                user.Registration,
                user.Email,
                user.Permission
            };

            return Results.Ok(user);
        });


        group.MapDelete("{id}", async (AppDbContext context, int id) =>
        {
            var user = await context.Users.FindAsync(id);
            if (user is null)
                return Results.NotFound(ErrorResponse.From("Usuário não encontrado", $"Usuário com ID {id} não existe"));
            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return Results.Ok(new
            {
                message = "Usuário deletado com sucesso",
                deletedUser = new
                {
                    user.Id,
                    user.Name,
                    user.Registration,
                    user.Email
                }
            });
        });

        return group;
    }
}