using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace TestLogin
{
    public class Encriptar
    {
        public string HashMetodo(string contra)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(contra);
            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
        public string hashUsuarioContra(string usuario, string contra)
        {
            return HashMetodo(usuario + contra);
        }
    }
}
