using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Aplication.Models.Response;
using Aplication.Models.Request;

namespace Aplication.Interfaces.ICliente
{
    public interface IClienteService
    {
        // Listar
        Task<List<ClienteResponse>> GetAll();
        
        // Crear
        Task<ClienteResponse> CreateCliente(ClienteRequest clienteRequest);

        // Eliminar
        Task<ClienteResponse> RemoveCliente(Guid id);

        // Consultar
        Task<ClienteResponse> GetClienteById(Guid id);
    }
}
