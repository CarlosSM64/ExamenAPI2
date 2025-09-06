using ExamenAPI2.Entidades;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ExamenAPI2.Logica
{
    public class FuncionEndPoint
    {
        private readonly string _connectionString;

        public FuncionEndPoint(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<Usuario> GetAll()
        {
            using var conn = new SqlConnection(_connectionString);
            return conn.Query<Usuario>("SELECT * FROM Usuario");
        }
        public Usuario? Getbyid(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            return conn.QueryFirstOrDefault<Usuario>("SELECT * FROM Usuario WHERE Id = @Id", new { Id = id });
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Execute("DELETE FROM Usuario WHERE Id=@Id", new { Id = id });
        }
        public void AddUsuario(Usuario usuario)
        {
            using var conn = new SqlConnection(_connectionString);
            var existingUser = conn.QueryFirstOrDefault<Usuario>("SELECT * FROM Usuario WHERE Email = @Email", new { Email = usuario.Email });
            if (existingUser != null)
            {
                throw new Exception("El correo ya está en uso.");
            }
            conn.Execute("INSERT INTO Usuario (ID, Nombre, Apellido, Email) VALUES (@ID, @Nombre, @Apellido, @Email)", usuario);



        }
    }
}


