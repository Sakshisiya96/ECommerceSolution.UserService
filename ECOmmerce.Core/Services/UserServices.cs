using AutoMapper;
using ECOmmerce.Core.Dto;
using ECOmmerce.Core.Dto.R;
using ECOmmerce.Core.Entites;
using ECOmmerce.Core.RepositoryContracts;
using ECOmmerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOmmerce.Core.Services;

internal class UserServices : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IMapper _mapper;
    public UserServices(IUsersRepository usersRepository,IMapper mapper)
    {
        _usersRepository = usersRepository;
        _mapper = mapper;
    }
    public async Task<AuthenticationResponse?> Login(LoginRequest login)
    {

        ApplicationUser? appUser= await _usersRepository.GetUserByEmailAndPassword(login.Email, login.Password);
        if (appUser == null)
        {
            return null;
        }
        // return new AuthenticationResponse(appUser.UserId, appUser.Email, appUser.PersonName,appUser.Gender,"Token",Success:true);
        return _mapper.Map<AuthenticationResponse>(appUser) with { Success=true,Token="token"};
             
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequets register)
    {
        var registerUser = new ApplicationUser()
        {
            Email = register.Email,
            Password = register.Password,
            PersonName = register.PersonName,
            Gender = register.Gender.ToString()
        };
       ApplicationUser? appUSer= await _usersRepository.AddUser(registerUser);
        if(appUSer == null)
        {
            return null;
        }
        //   return new AuthenticationResponse(appUSer.UserId,appUSer.Gender,appUSer.PersonName,appUSer.Email,"Token",Success:true);
        return _mapper.Map<AuthenticationResponse>(appUSer) with { Success = true, Token = "token" };

    }
}
