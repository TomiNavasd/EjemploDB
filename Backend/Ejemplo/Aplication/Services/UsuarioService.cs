using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Aplication.Interfaces.IUsuario;
using Aplication.Models.Request;
using Aplication.Models.Response;

namespace Aplication.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioCommand _usuarioCommand;
        private readonly IUsuarioQuery _usuarioQuery;
        public UsuarioService(IUsuarioCommand usuarioCommand, IUsuarioQuery usuarioQuery)
        {
            _usuarioCommand = usuarioCommand;
            _usuarioQuery = usuarioQuery;
        }

        public async Task<UsuarioResponse> CreateUsuario(UsuarioRequest usuarioRequest)
        {
            var usuario = new Usuario
            {
                Username = usuarioRequest.Username,
                Password = usuarioRequest.Password,
            };
            await _usuarioCommand.InsertUsuario(usuario);
            return new UsuarioResponse
            {
                IdUsuario = usuario.Id,
                Username = usuario.Username,
                Password = usuario.Password
            };
        }

        public async Task<List<UsuarioResponse>> GetAllUsuarios()
        {
            var usuarios = _usuarioQuery.GetUsuarios();
            return usuarios.Select(c => new UsuarioResponse
            {
                IdUsuario = c.Id,
                Username = c.Username,
                Password = c.Password
            }).ToList();
        }

        public async Task<UsuarioResponse> RemoveUsuario(Guid id)
        {
            var usuario = await _usuarioQuery.GetUsuarioById(id);
            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuario not found");
            }
            await _usuarioCommand.DeleteUsuario(usuario);
            return new UsuarioResponse
            {
                IdUsuario = usuario.Id,
                Username = usuario.Username,
                Password = usuario.Password
            };
        }

        public async Task<UsuarioResponse> UpdateUsuario(UsuarioRequest usuarioRequest, Guid Id)
        {
            var usuario = await _usuarioQuery.GetUsuarioById(Id);
            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuario not found");
            }
            usuario.Username = usuarioRequest.Username;
            usuario.Password = usuarioRequest.Password;
            await _usuarioCommand.UpdateUsuario(usuario);
            return new UsuarioResponse
            {
                IdUsuario = usuario.Id,
                Username = usuario.Username,
                Password = usuario.Password
            };


        }
    }
}
