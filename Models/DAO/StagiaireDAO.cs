using EXAMMM.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace EXAMMM.DAO
{
    public class StagiaireDAO
    {
        private readonly string _connectionString;

        public StagiaireDAO(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<Stagiaire> GetAll()
        {
            var list = new List<Stagiaire>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Nom, Prenom, Email, Universite, Telephone, DateNaissance FROM Stagiaires";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Stagiaire
                            {
                                Id = reader.GetInt32(0),
                                Nom = reader.GetString(1),
                                Prenom = reader.GetString(2),
                                Email = reader.GetString(3),
                                Universite = reader.GetString(4),
                                Telephone = reader.GetString(5),
                                DateNaissance = reader.GetDateTime(6)
                            });
                        }
                    }
                }
            }

            return list;
        }


        public Stagiaire GetById(int id)
        {
            Stagiaire s = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Nom, Prenom, Email, Universite, Telephone, DateNaissance FROM Stagiaires WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            s = new Stagiaire
                            {
                                Id = reader.GetInt32(0),
                                Nom = reader.GetString(1),
                                Prenom = reader.GetString(2),
                                Email = reader.GetString(3),
                                Universite = reader.GetString(4),
                                Telephone = reader.GetString(5),
                                DateNaissance = reader.GetDateTime(6)
                            };
                        }
                    }
                }
            }

            return s;
        }

        public void Add(Stagiaire s)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Stagiaires (Nom, Prenom, Email, Universite, Telephone, DateNaissance) 
                       VALUES (@Nom, @Prenom, @Email, @Universite, @Telephone, @DateNaissance)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nom", s.Nom);
                    cmd.Parameters.AddWithValue("@Prenom", s.Prenom);
                    cmd.Parameters.AddWithValue("@Email", s.Email);
                    cmd.Parameters.AddWithValue("@Universite", s.Universite);
                    cmd.Parameters.AddWithValue("@Telephone", s.Telephone);
                    cmd.Parameters.AddWithValue("@DateNaissance", s.DateNaissance);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Stagiaire s)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
            UPDATE Stagiaires 
            SET Nom = @Nom, 
                Prenom = @Prenom, 
                Email = @Email, 
                Universite = @Universite, 
                Telephone = @Telephone, 
                DateNaissance = @DateNaissance
            WHERE Id = @Id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nom", s.Nom);
                    cmd.Parameters.AddWithValue("@Prenom", s.Prenom);
                    cmd.Parameters.AddWithValue("@Email", s.Email);
                    cmd.Parameters.AddWithValue("@Universite", s.Universite);
                    cmd.Parameters.AddWithValue("@Telephone", s.Telephone);
                    cmd.Parameters.AddWithValue("@DateNaissance", s.DateNaissance);
                    cmd.Parameters.AddWithValue("@Id", s.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Stagiaires WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
