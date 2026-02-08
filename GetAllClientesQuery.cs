using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueryObjectPattern
{
    public class GetAllClientesQuery
    {
        private readonly string _connectionString;

        public GetAllClientesQuery(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<Cliente> Execute()
        {
            var clientes = new List<Cliente>();
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT Id, Nombre, Email FROM Clientes";
            using var command = new SqlCommand(sql, connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                clientes.Add(new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                });
            }
            return clientes;
        }
    }
}