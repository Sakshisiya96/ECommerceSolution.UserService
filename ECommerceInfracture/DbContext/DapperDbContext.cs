using AutoMapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceInfracture.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;//ase interface fro all the db connection
        public DapperDbContext(IConfiguration configuration) {
        _configuration = configuration;
            string connectionString = _configuration.GetConnectionString("PostgresConnection");
            //Create a new NpgSqlConnection using the connection string 
           _connection= new NpgsqlConnection(connectionString);
        }
        public IDbConnection DbConnection => _connection;

    }
}
