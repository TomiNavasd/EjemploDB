using Aplication.Interfaces.ICliente;
using Domain.Entities;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Command
{
    public class ClienteCommand : IClienteCommand
    {
        private readonly EjemploDbContext _context;

        public ClienteCommand(EjemploDbContext context)
        {
            _context = context;
        }

        public Task DeleteCliente(Cliente cliente)
        {
            throw new NotImplementedException();
        }

        public async Task InsertCliente(Cliente cliente)
        {
            _context.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public Task UpdateCliente(Cliente cliente)
        {
            throw new NotImplementedException();
        }
    }
}
