using System;
using System.Text.RegularExpressions;

namespace csharp
{
    class First
    {
        public static void Main(string[] args)
        {
            Gen gen = new();
            PassForDB pfdb = new();
            DBpassword dbp = new();
            PasswordHasher hasher = new();

            bool isValid = true;
            bool exit = false;

            File.Delete("/home/andrasgotts/Documents/Main/thishome/programmingstuffs/csharpwithtests/MyProject.Tests/test.db");

            DBlogins dblt = new("pass");
            dblt.CreateLoginsTableTest();
            dblt.InsertIntoLoginsTableTest();
            Login l = dblt.ReadSingleLoginTest(1);
            List<Login> ll = dblt.OrderLoginsTableTest();
            Console.WriteLine(l.date);
            foreach (Login lo in ll)
            {
                Console.WriteLine(lo.account + " + " + lo.date);
            }
            
            dblt.UpdateLoginsTableTest(1,"outlookCHANGED", " ", " ",true,false,false);

            l = dblt.ReadSingleLoginTest(1);
            Console.WriteLine(l.account +" user: " + l.username+" pass: " + l.password+" date: " + l.date);
            
            char yon = pfdb.YesOrNo("Delete files Y/n ","Delete files Y/n ");
            if (yon == 'y') {
                try
                {
                    File.Delete("/home/andrasgotts/Documents/Main/thishome/programmingstuffs/csharpwithtests/MyProject.Tests/hello.db");
                    File.Delete("/home/andrasgotts/Documents/Main/thishome/programmingstuffs/csharpwithtests/MyProject.Tests/pass.db");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }

            dbp.CreateUserPassTable();
            bool passwordq = dbp.AnyPasswords();
            string pass;
            if (passwordq == false)
            {
                pass = CreatePasswordString(pfdb, gen);
                string hashedPass = hasher.HashPassword(pass);
                dbp.AddUserPass(hashedPass);
                DBlogins dbl = new(hashedPass);
                dbl.CreateLoginsTable();
                //Console.WriteLine("Menu\n 1) View Logins\n 2) Add new login\n 3) Delete Login 4) exit");
                while (!exit)
                {
                    int menu = pfdb.Menu();
                    switch (menu)
                    {
                        case 1:
                            dbl.ReadLoginTable();
                            break;
                        case 2:
                            AddNewLogin(pfdb, gen, dbl);
                            break;
                        case 3:
                            DeleteLogin(pfdb, dbl);
                            break;
                        case 4:
                            bool tmp = false;
                            tmp = Exit(pfdb);
                            exit = tmp;
                            break;
                        default:
                            break;
                    }
                    //exit = true;
                }
            }
            else
            {
                pass = pfdb.EnterPass("Enter Password: ", "Enter Password: ");
                string userpass = dbp.ReadUserPass();
                isValid = hasher.VerifyPassword(pass, userpass);
                if (isValid != true)
                {
                    Console.WriteLine("Incorrect password!");
                    Environment.Exit(0);
                }
                else
                {
                    DBlogins dbl = new(userpass);
                    //Console.WriteLine("Menu\n 1) View Logins\n 2) Add new login\n 3) Delete Login 4) exit");
                    while (!exit)
                    {
                        int menu = pfdb.Menu();
                        switch (menu)
                        {
                            case 1:
                                Console.Clear();
                                dbl.ReadLoginTable();
                                break;
                            case 2:
                                Console.Clear();
                                AddNewLogin(pfdb, gen, dbl);
                                break;
                            case 3:
                                Console.Clear();
                                DeleteLogin(pfdb, dbl);
                                break;
                            case 4:
                                Console.Clear();
                                bool tmp = false;
                                tmp = Exit(pfdb);
                                exit = tmp;
                                break;
                            default:
                                break;
                        }
                        //exit = true;
                    }

                }
            }


        }
        public static string CreatePasswordString(PassForDB pfdb, Gen gen)
        {
            //Console.WriteLine("Set Password");
            string pass1 = " ";
            ///*
            char rl = ' ';
            
            //STRONG PASSWORD?
            rl = pfdb.YesOrNo("Use auto Strong password ? [Y/n] ", "Use auto Strong password ? [Y/n] ");
            if (rl == 'y')
            {
                pass1 = gen.PassGuaranteedGen();
                Console.WriteLine(pass1);
            }
            else if (rl == 'n')
            {
                //Console.WriteLine("no");
                pass1 = pfdb.EnterPass("Password: ", "Password: ");
            }
            //*/
            //pass1 = pfdb.EnterPass("Set Password: ", "Set Password: ");
            return pass1;
        }
        public static bool Exit(PassForDB pfdb)
        {
            bool Flag = false;
            char rl = ' ';
            rl = pfdb.YesOrNo("Exit: [Y/n] ", "Exit: [Y/n] ");
            if (rl == 'y')
            {
                Console.WriteLine("yes");
                Flag = true;
            }
            else if (rl == 'n')
            {
                Console.WriteLine("no");
                Flag = false;
            }
            return Flag;
        }
        public static void AddNewLogin(PassForDB pfdb, Gen gen, DBlogins db)
        {
            char rl = ' ';
            rl = pfdb.YesOrNo("Add login: [Y/n] ", "Add login: [Y/n] ");
            if (rl == 'y')
            {
                Console.Clear();
                Console.WriteLine("yes");
                //
                //Console.WriteLine("Account type: ");
                string account = pfdb.EnterDetail("Account type: ", "Account type: ");
                //Console.WriteLine("Username type: ");
                string user = pfdb.EnterDetail("Username: ", "Username: ");
                //Console.WriteLine("Password type: ");
                string pass = "";
                //STRONG PASSWORD?
                rl = pfdb.YesOrNo("Use auto Strong password ? [Y/n] ", "Use auto Strong password ? [Y/n] ");
                if (rl == 'y')
                {
                    //Console.WriteLine("yes");
                    pass = gen.PassGuaranteedGen();
                }
                else if (rl == 'n')
                {
                    //Console.WriteLine("no");
                    pass = pfdb.EnterPass("Password: ", "Password: ");
                }
                db.AddLogin(account, user, pass);
                Console.WriteLine("Login added");

            }
            else if (rl == 'n')
            {
                Console.WriteLine("no");
            }
            //
        }
        public static void DeleteLogin(PassForDB pfdb, DBlogins db)
        {
            int id = pfdb.EnterInt("id number: ", "id number: ");
            db.DeleteLogin(id);
        }

        

    }

    public struct Login (string _id,string _account,string _username,string _password,string _date)
    {
        public string id { get; init; } = _id;
        public string account { get; init; } = _account;
        public string username { get; init; } = _username;
        public string password { get; init; } = _password;
        public string date { get; init; } = _date;
    }

    class PassForDB
    {
        public string EnterDetail(string exp, string exprep)
        {
            Console.Write(exp);
            string rl = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(rl) == true || ValidateString(rl) == false)
            {
                Console.Write("\n Try again | " + exprep);
                rl = Console.ReadLine();
            }
            Console.Write("\n");
            return rl;
        }
        public string EnterPass(string exp, string exprep)
        {
            Console.Write(exp);
            string rl = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(rl) == true)// || ValidateStringPass(rl) == false)
            {
                Console.Write("\n Try again | " + exprep);
                rl = Console.ReadLine();
            }
            Console.Write("\n");
            return rl;
        }
        public int EnterInt(string exp, string exprep)
        {
            Console.Write(exp);
            string rl = Console.ReadLine();
            int temp;
            while (string.IsNullOrWhiteSpace(rl) == true || int.TryParse(rl, out temp) == false)
            {
                Console.Write("\n Try again | " + exprep);
                rl = Console.ReadLine();
            }
            int theout = int.Parse(rl);
            Console.Write("\n");
            return theout;
        }
        public bool EnterIntTest(string theInt)
        {
            int temp;
            bool flag;
            if (string.IsNullOrWhiteSpace(theInt) == true || int.TryParse(theInt, out temp) == false)
            {
                flag = false;
            }
            else
            {
                flag = true;
                
            }
            //int theout = int.Parse(theInt);
            return flag;
        }
        public char YesOrNo(string exp, string exprep)
        {
            Console.Write(exp);
            char rl = Char.ToLower(Console.ReadKey().KeyChar);
            while (rl != 'n' && rl != 'y')
            {
                Console.Write("(input error)\n " + exprep);
                rl = Char.ToLower(Console.ReadKey().KeyChar);
            }
            Console.Write("\n");
            return rl;
        }
        public int Menu()
        {
            Console.WriteLine("Menu\n 1) View Logins\n 2) Add new login\n 3) Delete Login\n 4) exit");
            string a = Console.ReadKey().KeyChar.ToString();
            int temp;
            int m = 0;
            bool valid = int.TryParse(a, out temp);
            if (valid == true)
            {
                m = int.Parse(a);
            }
            Console.WriteLine(m);
            while (m != 1 && m != 2 && m != 3 && m != 4 && valid == false)
            {
                //Console.Clear();
                Console.Write("(input error)\n");
                Console.WriteLine("Menu\n 1) View Logins\n 2) Add new login\n 3) Delete Login\n 4) exit");
                int tmp;
                valid = int.TryParse(a, out tmp);
                if (valid == true)
                {
                    m = int.Parse(a);
                }
                Console.WriteLine(m);
            }
            Console.Write("\n");
            return m;
        }
        public static bool ValidateString(string s)
        {
            Regex r = new Regex(@"^[a-zA-Z]+$");
            return r.IsMatch(s);
        }
        public static bool ValidateStringPass(string s)
        {
            Regex r = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()\-_=+{};:,<.>])[A-Za-z\d!@#$%^&*()\-_=+{};:,<.>]{12,}$");
            /*
            //https://howtoregex.com/patterns
            Requirements:
            - Length: ≥12 characters
            - Uppercase: ≥1
            - Lowercase: ≥1
            - Numbers: ≥1
            - Special chars: ≥1
            */
            return r.IsMatch(s);
        }
    }
}