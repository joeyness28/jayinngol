using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using MySql.Data.MySqlClient;
using christphil.Model;
using christphil.Interface;
using christphil.DataCon;

namespace christphil.Repository
{
    public class ResidentRepository : IResidentRepository
    {
        private readonly DbConnection db = new DbConnection();

        public void Add(Resident resident)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO residents (name, age, sex, contact_no) VALUES (@name, @age, @sex, @contact)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", resident.Name);
                cmd.Parameters.AddWithValue("@age", resident.Age);
                cmd.Parameters.AddWithValue("@sex", resident.Sex);
                cmd.Parameters.AddWithValue("@contact", resident.ContactNo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Resident resident)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "UPDATE residents SET name=@name, age=@age, sex=@sex, contact_no=@contact WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", resident.Id);
                cmd.Parameters.AddWithValue("@name", resident.Name);
                cmd.Parameters.AddWithValue("@age", resident.Age);
                cmd.Parameters.AddWithValue("@sex", resident.Sex);
                cmd.Parameters.AddWithValue("@contact", resident.ContactNo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM residents WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Resident> GetAll()
        {
            List<Resident> list = new List<Resident>();

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM residents";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Resident
                    {
                        Id = dr.GetInt32("id"),
                        Name = dr.GetString("name"),
                        Age = dr.GetInt32("age"),
                        Sex = dr.GetString("sex"),
                        ContactNo = dr.GetString("contact_no")
                    });
                }
            }
            return list;
        }
    }
}
