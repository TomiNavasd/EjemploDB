using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Aplication.Interfaces.ICliente;
using Aplication.Models.Request;
using Aplication.Models.Response;


namespace Aplication.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteCommand _clienteCommand;
        private readonly IClienteQuery _clienteQuery;

        public ClienteService(IClienteCommand clienteCommand, IClienteQuery clienteQuery)
        {
            _clienteCommand = clienteCommand;
            _clienteQuery = clienteQuery;
        }

        public async Task<ClienteResponse> CreateCliente(ClienteRequest clienteRequest)
        {
            var cliente = new Cliente
            {
                Nombre = clienteRequest.Nombre,
                Apellido = clienteRequest.Apellido,
                Dni = clienteRequest.Dni
            };

            await _clienteCommand.InsertCliente(cliente);
            return new ClienteResponse
            {
                IdCliente = cliente.Id,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Dni = cliente.Dni
            };
        }

        public async Task<List<ClienteResponse>> GetAll()
        {
            var clientes = _clienteQuery.GetClientes();

            return clientes.Select(c => new ClienteResponse
            {
                IdCliente = c.Id,
                Nombre = c.Nombre,
                Apellido = c.Apellido,
                Dni = c.Dni
            }).ToList();

        }

        public Task<ClienteResponse> GetClienteById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ClienteResponse> RemoveCliente(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
