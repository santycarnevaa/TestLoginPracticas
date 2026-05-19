using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; 
using Microsoft.Data.SqlClient;


namespace TestLogin
{
    public class CD_conexion
    {

        private readonly SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder();
        public CD_conexion()
        {


            sb.DataSource = "localhost";
            sb.InitialCatalog = "SistemaUsuariosDB";
            sb.IntegratedSecurity = true;
            sb.TrustServerCertificate = true;
        }

        public SqlConnection Conectar()
        {
            try
            {
                SqlConnection cn = new SqlConnection(sb.ConnectionString);
                cn.Open();
                return cn;

            }
            catch (Exception ex)
            {

                throw new Exception("Error al conectar a la base de datos: " + ex.Message);
            }

        }

       // public void Leer()
     //   {
     //       string queryString = "SELECT * FROM dbo.tabla";
    //        try
     //       {
     //           SqlConnection connection = Conectar();
     //           SqlCommand command = new SqlCommand(queryString, connection);
//
    //            using (SqlDataReader reader = command.ExecuteReader())
    //            {
    //                while (reader.Read())
    //                {
    //                    int id = Convert.ToInt32(reader["id"]);
    //                    string nombre = reader["nombre"].ToString();
    //                    string apellido = reader["apellido"].ToString();
    //                    Console.WriteLine($"ID: {id}, Nombre: {nombre}, Apellido: {apellido}");
    //                }



      //          }

    //        }
         //   catch (Exception ex)
        //    {
        //        Console.WriteLine("Error al leer los datos: " + ex.Message);
        //    }
    //    }
    }
}