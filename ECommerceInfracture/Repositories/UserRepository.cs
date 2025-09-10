using ECOmmerce.Core.Dto;
using ECOmmerce.Core.Entites;
using ECOmmerce.Core.RepositoryContracts;
using ECommerceInfracture.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace ECommerceInfracture.Repositories;

internal class UserRepository : IUsersRepository
{
    private readonly DapperDbContext _dbContext;
    public UserRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        user.UserId = Guid.NewGuid();
        //Sql Query to insert user data into the database
        string query="Insert into public.\"Users\"(\"UserId\",\"Email\",\"Password\",\"PersonName\",\"Gender\") values(@UserId,@Email,@Password,@PersonName,@Gender)";
        //ExecuteAsync- is a sql command(insert,update,delete) that does retutn number of affected rows
       int rowAffected= await _dbContext.DbConnection.ExecuteAsync(query, user);
        if (rowAffected > 0)
        {
            return user;
        }
       
        return null;
    }

    public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
    {

        string query="select * from public.\"Users\"Where \"Email\"=@Email AND \"Password\"=@Password";
        var parameter = new { Email = email, Password = password };
       ApplicationUser? user= await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameter);
        //return new ApplicationUser()
        //{
        //    UserId = Guid.NewGuid(),
        //    Email = email,
        //    Password = password,
        //    PersonName = "Test User",
        //    Gender = GenderOption.Male.ToString()
        //};
        return user;

    }
}
