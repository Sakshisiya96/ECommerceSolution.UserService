using ECOmmerce.Core.Dto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOmmerce.Core.Validator
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
      public LoginRequestValidator() {
            RuleFor(temp => temp.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Invalid Email" +
                "Address");
            //Password
            RuleFor(temp => temp.Password).NotEmpty().WithMessage("Password is required").EmailAddress().WithMessage("Invalid Password" +
    "Address");
        }
    }
}
