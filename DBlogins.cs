using Microsoft.Data.Sqlite;

namespace csharp
{
    class DBlogins
    {
        readonly string baseConnectionString = "Data Source=hello.db";
        private string password;
        public DBlogins(string _password)
        {
            password = _password;
        }

        private SqliteConnection InitDB()
        {
            var connectionString = new SqliteConnectionStringBuilder(baseConnectionString)
            {
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = password
            }.ToString();
            using var connection = new SqliteConnection(connectionString);
            return connection;
        }
        private SqliteConnection InitDBtest()
        {
            var connectionString = new SqliteConnectionStringBuilder("Data Source=/home/andrasgotts/Documents/Main/thishome/programmingstuffs/csharpwithtests/MyProject.Tests/test.db")
            {
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = "pass"
            }.ToString();
            using var connection = new SqliteConnection(connectionString);
            return connection;
        }
        public void CreateLoginsTable()
        {
            SqliteConnection c = InitDB();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS login (
                    id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    account TEXT NOT NULL,
                    username TEXT NOT NULL,
                    pass TEXT NOT NULL
                );

                INSERT INTO login
                VALUES (1, 'gmail', 'dog@gmail.com', 'cat'),
                       (2, 'dog', 'square', 'circle'),
                       (3, 'dog', 'car', 'train');
            """;
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }
        public void DROPloginsTABLE()
        {
            SqliteConnection c = InitDB();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                DROP TABLE IF EXISTS login;
            """;
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }
        public void AddLogin(string account, string user, string pass)
        {
            SqliteConnection c = InitDB();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                INSERT INTO login (account,username,pass)
                VALUES ($account, $user, $pass);
            """;
            command.Parameters.AddWithValue("$account", account);
            command.Parameters.AddWithValue("$user", user);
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
        public void DeleteLogin(string account)
        {
            SqliteConnection c = InitDB();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                DELETE FROM login
                WHERE username = $account;
            """;
            command.Parameters.AddWithValue("$account", account);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }
        public void DeleteLogin(int id)
        {
            SqliteConnection c = InitDB();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                DELETE FROM login
                WHERE id = $id;
            """;
            command.Parameters.AddWithValue("$id", id);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }

        }
        public void ReadLoginTable()
        {

            SqliteConnection c = InitDB();
            c.Open();

            using var command = c.CreateCommand();
            command.CommandText = """
                SELECT *
                FROM login
            """;
            try
            {
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader.GetString(0);
                    string account = reader.GetString(1);
                    string username = reader.GetString(2);
                    string password = reader.GetString(3);

                    Console.WriteLine($"Id: {id} | Account: {account} |[ UserName: {username} | Password: {password} ]");
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
            }

        }
        public void CreateLoginsTableTest()
        {
            SqliteConnection c = InitDBtest();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS login (
                    id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    account TEXT NOT NULL,
                    username TEXT NOT NULL,
                    pass TEXT NOT NULL,
                    date TEXT NOT NULL
                );
            """;
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }

        public void InsertIntoLoginsTableTest()
        {
            SqliteConnection c = InitDBtest();
            c.Open();
            var command = c.CreateCommand();
            command.CommandText = """
                INSERT INTO login
                VALUES (1, 'gmail', 'dog@gmail.com', 'cat',datetime('now', 'localtime')),
                       (2, 'dog', 'square', 'circle',datetime('now', 'localtime')),
                       (3, 'dog', 'car', 'train',datetime('now', 'localtime'));
            """;
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }
        public void UpdateLoginsTableTest(int _id, string _account, string _username, string _pass, bool a, bool u, bool p)
        {
            SqliteConnection c = InitDBtest();
            c.Open();
            var command = c.CreateCommand();
            if (a==true&&u==true&&p==true)
            {
                command.CommandText = """
                UPDATE login
                SET account = $account,
                    username = $username,
                    pass = $pass,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$account", _account);
                command.Parameters.AddWithValue("$username", _username);
                command.Parameters.AddWithValue("$pass", _pass);
            }
            else if (a==true&&u==true&&p==false)
            {
                command.CommandText = """
                UPDATE login
                SET account = $account,
                    username = $username,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$account", _account);
                command.Parameters.AddWithValue("$username", _username);
            }
            else if (a==true&&u==false&&p==true)
            {
                command.CommandText = """
                UPDATE login
                SET account = $account,
                    pass = $pass,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$account", _account);
                command.Parameters.AddWithValue("$pass", _pass);
            }
            else if (a==false&&u==true&&p==true)
            {
                command.CommandText = """
                UPDATE login
                SET username = $username,
                    pass = $pass,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$username", _username);
                command.Parameters.AddWithValue("$pass", _pass);
            }
            //
            else if (a==false&&u==false&&p==true)
            {
                command.CommandText = """
                UPDATE login
                SET pass = $pass,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$pass", _pass);
            }
            else if (a==true&&u==false&&p==false)
            {
                command.CommandText = """
                UPDATE login
                SET account = $account,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$account", _account);
            }
            else if (a==false&&u==true&&p==false)
            {
                command.CommandText = """
                UPDATE login
                SET username = $username,
                    date = datetime('now', 'localtime')
                WHERE
                    id = $id
                """;
                command.Parameters.AddWithValue("$id", _id);
                command.Parameters.AddWithValue("$username", _username);
            }
            //
            else if (a==false&&u==false&&p==false)
            {
                //no change
            }
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
        }

        public List<Login> OrderLoginsTableTest()
        {
            SqliteConnection c = InitDBtest();
            c.Open();
            Login l = new();
            List<Login> ll = new List<Login>();
            var command = c.CreateCommand();
            command.CommandText = """
                SELECT id,account,username,pass,date
                FROM login
                ORDER BY
                    account ASC
                        
            """;
            try
            {
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    l = new Login(reader.GetString(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),reader.GetString(4));
                    ll.Add(l);
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
            return ll;
        }
        
        public Login ReadSingleLoginTest(int _id)
        {
            
            SqliteConnection c = InitDBtest();
            c.Open();
            Login l = new();
            using var command = c.CreateCommand();
            command.CommandText = """
                SELECT id,account,username,pass,date
                FROM login
                WHERE id = $id
            """;
            command.Parameters.AddWithValue("$id", _id);
            try
            {
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    l = new Login(reader.GetString(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),reader.GetString(4));
                }
            }
            catch (Exception e)
            {
                Console.Write(e);
            }
            return l;
        }
    }
}