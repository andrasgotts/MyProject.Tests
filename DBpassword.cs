using Microsoft.Data.Sqlite;

namespace csharp
{
    class DBpassword
    {
        readonly string passBaseConnectionString = "Data Source=pass.db";
        private SqliteConnection InitDBpass()
        {
            var connectionString = new SqliteConnectionStringBuilder(passBaseConnectionString)
            {
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = "pass"
            }.ToString();
            using var connection = new SqliteConnection(connectionString);
            return connection;
        }
        public void CreateUserPassTable()
        {
            bool exists = TableExists();
            if (exists == false)
            {
                SqliteConnection c = InitDBpass();
                c.Open();
                var command = c.CreateCommand();
                command.CommandText = """
                    CREATE TABLE IF NOT EXISTS userpass (
                        id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        pass TEXT NOT NULL
                    );
                """;
                command.ExecuteNonQuery();
                c.Close();
            }

        }
        private bool TableExists()
        {
            SqliteConnection c = InitDBpass();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                SELECT count(*)
                FROM sqlite_master
                WHERE type='table' AND name='userpass'
            """;

            try
            {
                object scalar = command.ExecuteScalar();
                int count = Convert.ToInt32(scalar);
                if (count > 0)
                {
                    return true;
                }
                else { return false; }
            }
            catch (Exception e)
            {
                Console.Write(e);
                return false;
            }
        }
        public bool AnyPasswords()
        {
            SqliteConnection c = InitDBpass();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                SELECT pass
                FROM userpass
            """;
            try
            {
                using var reader = command.ExecuteReader();
                string password = "";
                while (reader.Read())
                {
                    password = reader.GetString(0);
                }
                if (password == "")
                {
                    return false;
                }
                else
                {
                    return true;
                }
                /*
                int count = reader.GetInt32(0);
                if (count > 0)
                {
                    Console.WriteLine("MORE THAN 0");
                    return true;
                }
                else { 
                    Console.WriteLine("LESS THAN 1");
                    return false;
                }
                */
            }
            catch (Exception e)
            {
                Console.WriteLine("FAILURE", e);
                return false;
            }

        }
        public void AddUserPass(string pass)
        {
            SqliteConnection c = InitDBpass();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                INSERT INTO userpass (pass)
                VALUES ($pass);
            """;
            command.Parameters.AddWithValue("$pass", pass);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }
        public string ReadUserPass()
        {

            SqliteConnection c = InitDBpass();
            c.Open();

            using var command = c.CreateCommand();
            command.CommandText = """
                SELECT pass
                FROM userpass
                LIMIT 1
            """;


            try
            {
                using var reader = command.ExecuteReader();
                string password = "";
                while (reader.Read())
                {
                    password = reader.GetString(0);

                }
                return password;
            }
            catch (Exception e)
            {
                Console.Write(e);
                return "Error";
            }
        }
    }
}