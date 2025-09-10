using ECOmmerce.Core.Dto.R;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOmmerce.Core.Validator
{
    internal class RegisterRequestValidator : AbstractValidator<RegisterRequets>
    {
        public RegisterRequestValidator()
        {
            RuleFor(temp=>temp.PersonName).NotEmpty().WithMessage("Person Name is required").Length(1,50).WithMessage("Person Name cannot should be within 1 to 50 characters");
            RuleFor(temp=>temp.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Invalid Email");
            RuleFor(temp=>temp.Password).NotEmpty().WithMessage("Password is required").WithMessage("Invalid Password");
            RuleFor(temp=>temp.Gender).IsInEnum().WithMessage("Gender is required").WithMessage("Invalid GEnder");
        }
    }
}
