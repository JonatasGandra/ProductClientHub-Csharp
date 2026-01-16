using FluentValidation;
using ProductClientHub.Communication.Requests;

namespace ProductClientHub.API.UseCase.Clients.Register;

public class RegisterClientValidator : AbstractValidator<RequestClientJson>
{
    public RegisterClientValidator()
    {
        RuleFor(client => client.Name).NotEmpty().WithMessage("O nome não pode ser vazio");
        RuleFor(client => client.Email).EmailAddress().WithMessage("Email inválido");
        RuleFor(client => client.Email).NotEmpty().WithMessage("O Email não pode ser vazio");
    }
}
