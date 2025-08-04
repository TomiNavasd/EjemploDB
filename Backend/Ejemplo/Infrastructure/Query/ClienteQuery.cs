using Aplication.Interfaces.ICliente;
using Domain.Entities;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Query
{
    public class ClienteQuery : IClienteQuery
    {
        private readonly EjemploDbContext _context;

        public ClienteQuery(EjemploDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente> GetClienteById(Guid id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public List<Cliente> GetClientes()
        {
            return _context.Clientes.ToList();
        }
    }
}
