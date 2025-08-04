using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        // Relaciones
        public Guid? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
    }
}

