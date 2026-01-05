using backend.Dtos.Auth;
using FluentValidation;

namespace backend.Validations.Auth;

public class AuthValidator : AbstractValidator<LoginRequest>
{
    public AuthValidator()
    {
        RuleFor(x => x.Registration)
            .NotEmpty()
            .WithMessage("A matrícula é obrigatória")
            .MinimumLength(2)
            .WithMessage("A matrícula deve ter pelo menos 2 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("A senha deve ser obrigatória");
    }
}
