using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplication.Interfaces.IUsuario;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Query
{
    public class UsuarioQuery : IUsuarioQuery
    {
        private readonly EjemploDbContext _context;
        public UsuarioQuery(EjemploDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> GetUsuarioById(Guid id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public List<Usuario> GetUsuarios()
        {
            return _context.Usuarios.ToList();
        }
    }
}
