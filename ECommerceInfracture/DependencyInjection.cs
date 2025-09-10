using ECOmmerce.Core.RepositoryContracts;
using ECommerceInfracture.DbContext;
using ECommerceInfracture.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceInfracture;

public static class DependencyInjection
{
    /// <summary>
    /// Extension method to add Infrastructure services to the depencency injection container.
    /// </summary>
    /// <param name="service"></param>
    /// <returns></returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection service) {
        //Add services to the IOC container 
        service.AddSingleton<IUsersRepository, UserRepository>();
        service.AddTransient<DapperDbContext>();
        return service;
    }
}
