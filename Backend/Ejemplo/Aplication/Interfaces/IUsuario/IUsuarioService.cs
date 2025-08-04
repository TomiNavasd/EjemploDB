using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Aplication.Models.Request;
using Aplication.Models.Response;

namespace Aplication.Interfaces.IUsuario
{
    public interface IUsuarioService
    {
        // Listar
        Task<List<UsuarioResponse>> GetAllUsuarios();
        // Crear
        Task<UsuarioResponse> CreateUsuario(UsuarioRequest usuarioRequest);
        // Modificar
        Task<UsuarioResponse> UpdateUsuario(UsuarioRequest usuarioRequest,Guid Id);
        // Eliminar
        Task<UsuarioResponse> RemoveUsuario(Guid id);
    }
}
