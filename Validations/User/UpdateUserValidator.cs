using backend.Dtos.Users;
using FluentValidation;

namespace backend.Validations.User;

public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Registration)
            .NotEmpty().WithMessage("A matrícula é obrigatória")
            .MinimumLength(2).WithMessage("A matrícula deve ter pelo menos 2 caracteres")
            .MaximumLength(20).WithMessage("A matrícula deve ter no máximo 20 caracteres");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome é obrigatório")
            .MinimumLength(2).WithMessage("O nome deve ter pelo menos 2 caracteres")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O email é obrigatório")
            .EmailAddress().WithMessage("Email inválido");
    }
}
