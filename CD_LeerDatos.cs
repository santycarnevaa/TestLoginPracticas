using System;
using Microsoft.Data.SqlClient;

namespace TestLogin
{
    public class LeerDatos : CD_conexion
    {
        public bool validarUsuarios(string usuario)
        {
            bool encontrado = false;

            using (SqlConnection conexion = Conectar())
            {
                string query = "SELECT usuario FROM dbo.Usuarios;";

                SqlCommand cmd = new SqlCommand(query, conexion);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string usuarioDB = reader["usuario"].ToString();

                    if (usuarioDB == usuario)
                    {
                        encontrado = true;
                        break;
                    }
                }

                reader.Close();
            }

            return encontrado;
        }
        public bool validarContra(string contraseña, string usuario)
        {
            bool encontrado = false;
            using (SqlConnection conexion = Conectar())
            {
                string query = "SELECT PasswordHash FROM dbo.Passwords WHERE PasswordHash = @contraseña;";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string contraseñaDB = reader["PasswordHash"].ToString();
                    if (contraseñaDB == contraseña)
                    {
                        encontrado = true;
                        break;
                    }
                }
                reader.Close();
            }
            return encontrado;
        }

        public bool primerlogin(bool primerLogin, string usuario)
        {
            bool primerlogin = false;
            using (SqlConnection conexion = Conectar())
            {
                string query = "SELECT primerlogin FROM dbo.Usuarios WHERE usuario = @usuario";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string primerLoginDB = reader["primerLogin"].ToString();
                    if (primerLoginDB == primerLogin.ToString())
                    {
                        primerlogin = true;
                        break;
                    }
                }
                reader.Close();
            }
            return primerlogin;
        }
        public List<(int idPregunta, string respuestaHash)> ObtenerRespuestasSeguridad(string usuario)
        {
            var resultados = new List<(int, string)>();

            using (SqlConnection conexion = Conectar())
            {
                string query = @"SELECT rs.IdPregunta, rs.RespuestaHash
                         FROM dbo.Usuarios u
                         INNER JOIN dbo.RespuestasSeguridad rs 
                         ON u.IdUsuario = rs.IdUsuario
                         WHERE u.usuario = @usuario";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int idPregunta = Convert.ToInt32(reader["id_pregunta"]);
                    string respuestaHash = reader["respuesta_hash"].ToString();

                    resultados.Add((idPregunta, respuestaHash));
                }

                reader.Close();
            }

            return resultados;
        }
        public List<string> ObtenerPreguntas(string usuario)
        {
            List<string> preguntas = new List<string>();

            using (SqlConnection conexion = Conectar())
            {
                string query = @"SELECT p.pregunta
                         FROM dbo.Usuarios u
                         INNER JOIN dbo.RespuestasUsuario rs ON u.IdUsuario = rs.IdUsuario
                         INNER JOIN dbo.PreguntasSeguridad p ON rs.IdPregunta = p.IdPregunta
                         WHERE u.usuario = @usuario";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    preguntas.Add(reader["pregunta"].ToString());
                }

                reader.Close();
            }


            return preguntas;
        }
        public List<string> ObtenerPasswordsAnteriores(int idUser)
        {
            List<string> lista = new List<string>();

            using (SqlConnection conexion = Conectar())
            {
                string query = @"SELECT PasswordHash 
                         FROM dbo.Passwords 
                         WHERE IdUsuario = @idUser";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idUser", idUser);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(reader["PasswordHash"].ToString());
                }

                reader.Close();
            }

            return lista;
        }
        public int ObtenerIdUsuario(string usuario)
        {
            using (SqlConnection conexion = Conectar())
            {
                string query = "SELECT IdUsuario FROM dbo.Usuarios WHERE usuario = @usuario";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);

                object result = cmd.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }
}
