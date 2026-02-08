using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueryObjectPattern
{
    public class ClienteService
    {
        private readonly GetAllClientesQuery _query;

        public ClienteService(GetAllClientesQuery query)
        {
            _query = query;
        }

        public void MostrarClientes()
        {
            var clientes = _query.Execute();
            foreach (var cliente in clientes)
            {
                Console.WriteLine($"{cliente.Id} - {cliente.Nombre} - {cliente.Email}");
            }
        }
    }
}