using ECOmmerce.Core.ServiceContracts;
using ECOmmerce.Core.Services;
using ECOmmerce.Core.Validator;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceCore;

public static class DependencyInjection
{
    /// <summary>
    /// Extension method to add  core to the depencency injection container.
    /// </summary>
    /// <param name="service"></param>
    /// <returns></returns>
    public static IServiceCollection AddCore(this IServiceCollection service)
    {
        //Add services to the IOC container 
        service.AddTransient<IUsersService,UserServices>();
        service.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        service.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        return service;
    }
}
