using ECOmmerce.Core.Dto;
using ECOmmerce.Core.Dto.R;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOmmerce.Core.ServiceContracts;

public interface IUsersService
{
    /// <summary>
    /// Login method to authenticate user based on email and password.
    /// </summary>
    /// <param name="login"></param>
    /// <returns></returns>
    Task<AuthenticationResponse?>  Login(LoginRequest login);
    /// <summary>
    /// Register method to register a new user in the system.
    /// </summary>
    /// <param name="register"></param>
    /// <returns></returns>
    Task<AuthenticationResponse?> Register(RegisterRequets register);
}
