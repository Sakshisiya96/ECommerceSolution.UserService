using ECOmmerce.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace ECOmmerce.Core.RepositoryContracts;

public interface IUsersRepository
{
    /// <summary>
    /// Method to add a user to the data store and return the added user.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    Task<ApplicationUser?> AddUser(ApplicationUser user);
    /// <summary>
    /// Methof to retreve existing user by their email and password.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    Task<ApplicationUser?> GetUserByEmailAndPassword(string? email,string? password);
    
}
