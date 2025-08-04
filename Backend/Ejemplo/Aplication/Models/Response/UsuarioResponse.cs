using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Models.Response
{
    public class UsuarioResponse
    {
        public Guid IdUsuario { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
