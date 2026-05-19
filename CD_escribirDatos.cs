using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TestLogin
{
    public class CD_escribirDatos : CD_conexion
    {
        public void Registrar(string usuario, string nombre, string apellido, string correo, System.DateTime fechaNacimiento, string Rol)
        {
            try
            {
                using (var conexion = Conectar())
                using (var tran = conexion.BeginTransaction())
                {
                    int idRol;
                    if (!int.TryParse(Rol, out idRol))
                    {
                        var r = (Rol ?? string.Empty).Trim().ToLowerInvariant();
                        idRol = r switch
                        {
                            "usuario" => 1,
                            "administrador" => 2,
                            _ => throw new ArgumentException($"Rol inválido: {Rol}")
                        };
                    }

                    // Inserta usuario y devuelve el id generado
                    string insertUserSql = @"
                        INSERT INTO dbo.Usuarios (usuario, nombre, apellido, correo, fechaNacimiento, idRol, fechaAlta)
                        VALUES (@usuario, @nombre, @apellido, @correo, @fechaNacimiento, @idRol, @fechaAlta);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);
                    ";

                    int idUsuario;
                    using (var cmd = new SqlCommand(insertUserSql, conexion, tran))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@apellido", apellido);
                        cmd.Parameters.AddWithValue("@correo", correo);
                        cmd.Parameters.AddWithValue("@fechaNacimiento", fechaNacimiento);
                        cmd.Parameters.AddWithValue("@idRol", idRol);
                        cmd.Parameters.AddWithValue("@fechaAlta", DateTime.Now);
                        object res = cmd.ExecuteScalar();
                        idUsuario = Convert.ToInt32(res);
                    }

                    // Generar contraseña inicial, aplicar política: concatenar usuario+contraseña y hashearla
                    Encriptar encriptar = new Encriptar();
                    generarContra gen = new generarContra();
                    string plainPassword = gen.AutogenerarContra();
                    EnviarMail.sendMail(correo, "Generacion de usuario", plainPassword);
                    string passwordHash = encriptar.HashMetodo(usuario + plainPassword);

                    // Insertar en tabla Passwords (asumiendo idPassword es identity)
                    string insertPasswordSql = @"
                        INSERT INTO dbo.Passwords (idUsuario, passwordHash, fechaCreacion, esTemporal)
                        VALUES (@idUsuario, @passwordHash, @fechaCreacion, @esTemporal);
                    ";
                    using (var cmd2 = new SqlCommand(insertPasswordSql, conexion, tran))
                    {
                        cmd2.Parameters.AddWithValue("@idUsuario", idUsuario);
                        cmd2.Parameters.AddWithValue("@passwordHash", passwordHash);
                        cmd2.Parameters.AddWithValue("@fechaCreacion", DateTime.Now);
                        cmd2.Parameters.AddWithValue("@esTemporal", true);
                        cmd2.ExecuteNonQuery();
                    }

                    tran.Commit();

                    // Opcional: notificar o enviar plainPassword por correo al usuario según requerimiento 4
                    MessageBox.Show("Contraseña cambiada correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al escribir en la base de datos: " + ex.Message);
            }
        }

        //public void actualizar(string usuario, string contra)
        //{
        //    try
        //    {
        //        using (var conexion = Conectar())
        //        {
        //            string query = "UPDATE dbo.[user] SET contra = @contra WHERE usuario = @usuario;";
        //            using (var cmd = new SqlCommand(query, conexion))
        //            {
        //                Encriptar encriptar = new Encriptar();
        //                cmd.Parameters.AddWithValue("@usuario", usuario);
        //                cmd.Parameters.AddWithValue("@contra", encriptar.HashMetodo(contra));
        //                cmd.ExecuteNonQuery();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al actualizar la base de datos: " + ex.Message);
        //    }
        //}
        public bool ActualizarPassword(int idUser, string passwordHash)
        {
            using (SqlConnection conexion = Conectar())
            using (SqlTransaction tran = conexion.BeginTransaction())
            {
                try
                {
                    // 1. Insertar nueva contraseña (histórico)
                    string insertPass = @"INSERT INTO dbo.Passwords 
                                  (IdUsuario, PasswordHash, FechaCreacion, EsTemporal)
                                  VALUES (@idUser, @password, @fecha, @temporal)";

                    using (SqlCommand cmd1 = new SqlCommand(insertPass, conexion, tran))
                    {
                        cmd1.Parameters.AddWithValue("@idUser", idUser);
                        cmd1.Parameters.AddWithValue("@password", passwordHash);
                        cmd1.Parameters.AddWithValue("@fecha", DateTime.Now);
                        cmd1.Parameters.AddWithValue("@temporal", false);

                        cmd1.ExecuteNonQuery();
                    }

                    // 2. Actualizar primerLogin = false
                    string updateUser = @"UPDATE dbo.Usuarios 
                                  SET primerLogin = 0 
                                  WHERE IdUsuario = @idUser";

                    using (SqlCommand cmd2 = new SqlCommand(updateUser, conexion, tran))
                    {
                        cmd2.Parameters.AddWithValue("@idUser", idUser);
                        cmd2.ExecuteNonQuery();
                    }

                    // 3. Confirmar todo
                    tran.Commit();
                    return true;
                }
                catch
                {
                    // Si algo falla, se revierte TODO
                    tran.Rollback();
                    return false;
                }
            }
        }
    }
}
