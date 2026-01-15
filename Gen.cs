namespace csharp
{
    class Gen
    {
        char[] lowercase = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
        char[] uppercase = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
        char[] consonants = { 'b', 'c', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'm', 'n', 'p', 'q', 'r', 's', 't', 'v', 'w', 'x', 'y', 'z' };
        char[] vowels = { 'a', 'e', 'i', 'o', 'u', };
        char[] symbolsFull = { '!', '"', '#', '$', '%', '&', '\'', '(', ')', '*', '+', '-', '.', '/', ':', ';', '<', '=', '>', '?', '@', '[', '\\', ']', '^', '`', '{', '|', '}', '~' };
        char[] symbolsLimited = { '!', '#', '$', '%', '&', '(', ')', '*', '@', '^' };
        char[] symbolsReg = {'!', '@', '#', '$', '%', '^', '&', '*','(', ')', '\\', '-', '_', '=', '+', '{','}',';',':',',','<','>' };// !@#$%^&*()\-_=+{};:,<.>
        int whichSymbols = 1;
        //\!@#$%^&*() PAYPAL
        int[] numbers = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        int passwordLength = 12;
        int numOfTypes = 4;
        //double eachPercent = 100 / numOfTypes;
        string password = "";
        int tmp;

        public char[] Lowercase { get => lowercase; set => lowercase = value; }
        public char[] Uppercase { get => uppercase; set => uppercase = value; }
        public char[] Consonants { get => consonants; set => consonants = value; }
        public char[] Vowels { get => vowels; set => vowels = value; }
        public char[] SymbolsFull { get => symbolsFull; set => symbolsFull = value; }
        public char[] SymbolsLimited { get => symbolsLimited; set => symbolsLimited = value; }
        public char[] SymbolsReg { get => symbolsReg; set => symbolsReg = value; }
        public int WhichSymbols { get => whichSymbols; set => whichSymbols = value; }
        public int[] Numbers { get => numbers; set => numbers = value; }
        public int PasswordLength { get => passwordLength; set => passwordLength = value; }
        public int NumOfTypes { get => numOfTypes; set => numOfTypes = value; }
        public string Password { get => password; set => password = value; }
        public int Tmp { get => tmp; set => tmp = value; }

        public string GeneratePassword()
        {
            var rand = new Random();


            for (int i = 0; i < PasswordLength; i++)
            {
                int firstRandomNum = rand.Next(101);
                if (firstRandomNum < 25)
                {
                    Tmp = rand.Next(Lowercase.Length);
                    Password += Lowercase[Tmp];
                    //Console.WriteLine("LOWER [ "+password[i]+" ]");
                }
                else if (firstRandomNum < 50)
                {
                    Tmp = rand.Next(Uppercase.Length);
                    Password += Uppercase[Tmp];
                    //Console.WriteLine("UPPER [ "+password[i]+" ]");
                }
                else if (firstRandomNum < 75)
                {
                    if (WhichSymbols == 1)
                    {
                        Tmp = rand.Next(SymbolsLimited.Length);
                        Password += SymbolsLimited[Tmp];
                    }
                    else if (whichSymbols == 3)
                    {
                        Tmp = rand.Next(SymbolsReg.Length);
                        Password += SymbolsReg[Tmp];
                    }
                    else
                    {

                        Tmp = rand.Next(SymbolsFull.Length);
                        Password += SymbolsFull[Tmp];
                    }

                    //Console.WriteLine("SYMBOL [ "+password[i]+" ]");
                }
                else
                {
                    Tmp = rand.Next(Numbers.Length);
                    Password += Numbers[Tmp];
                    //Console.WriteLine("NUMBER [ "+password[i]+" ]");
                }
            }
            return Password;
        }
        public string PassGuaranteedGen ()
        {
            string OnePassPool = "";
            whichSymbols =3;
            var rand = new Random();

            passwordLength=14;
            Tmp = rand.Next(Lowercase.Length);
            OnePassPool += Lowercase[Tmp];
            Tmp = rand.Next(Uppercase.Length);
            OnePassPool += uppercase[Tmp];
            Tmp = rand.Next(Numbers.Length);
            OnePassPool += Numbers[Tmp];
            Tmp = rand.Next(SymbolsReg.Length);
            OnePassPool += SymbolsReg[Tmp];

            for (int i = 0; i < PasswordLength-4; i++)
            {
                int firstRandomNum = rand.Next(101);
                if (firstRandomNum < 25)
                {
                    Tmp = rand.Next(Lowercase.Length);
                    OnePassPool += Lowercase[Tmp];
                    //Console.WriteLine("LOWER [ "+password[i]+" ]");
                }
                else if (firstRandomNum < 50)
                {
                    Tmp = rand.Next(Uppercase.Length);
                    OnePassPool += Uppercase[Tmp];
                    //Console.WriteLine("UPPER [ "+password[i]+" ]");
                }
                else if (firstRandomNum < 75)
                {
                    if (WhichSymbols == 1)
                    {
                        Tmp = rand.Next(SymbolsLimited.Length);
                        OnePassPool += SymbolsLimited[Tmp];
                    }
                    else if (whichSymbols == 3)
                    {
                        Tmp = rand.Next(SymbolsReg.Length);
                        OnePassPool += SymbolsReg[Tmp];
                    }
                    else
                    {

                        Tmp = rand.Next(SymbolsFull.Length);
                        OnePassPool += SymbolsFull[Tmp];
                    }

                    //Console.WriteLine("SYMBOL [ "+password[i]+" ]");
                }
                else
                {
                    Tmp = rand.Next(Numbers.Length);
                    OnePassPool += Numbers[Tmp];
                    //Console.WriteLine("NUMBER [ "+password[i]+" ]");
                }
            }
            string scrambledPass = StringMixer(OnePassPool);
            return scrambledPass;
        }
        public string GenerateCVpassword()
        {
            string pass = "";
            var rand = new Random();

            Tmp = rand.Next(Consonants.Length);
            pass += Consonants[Tmp];

            Tmp = rand.Next(Vowels.Length);
            pass += Vowels[Tmp];

            Tmp = rand.Next(Consonants.Length);
            pass += Consonants[Tmp];

            pass += '-';

            Tmp = rand.Next(Consonants.Length);
            pass += Consonants[Tmp];

            Tmp = rand.Next(Vowels.Length);
            pass += Vowels[Tmp];

            Tmp = rand.Next(Consonants.Length);
            pass += Consonants[Tmp];

            pass += '-';

            Tmp = rand.Next(Consonants.Length);
            pass += Consonants[Tmp];

            Tmp = rand.Next(Vowels.Length);
            pass += Vowels[Tmp];

            Tmp = rand.Next(Consonants.Length);
            pass += Consonants[Tmp];
            return pass;
        }
        static void Fisher_Yates(int[] array)
        {
            var rand = new Random();
            int arraysize = array.Length;
            int random;
            int temp;

            for (int i = 0; i < arraysize; i++)
            {
                random = i + (int)(rand.NextDouble() * (arraysize - i));

                temp = array[random];
                array[random] = array[i];
                array[i] = temp;
            }
        }

        public static string StringMixer(string s)
        {
            string output = "";
            int arraysize = s.Length;
            int[] randomArray = new int[arraysize];

            for (int i = 0; i < arraysize; i++)
            {
                randomArray[i] = i;
            }

            Fisher_Yates(randomArray);

            for (int i = 0; i < arraysize; i++)
            {
                output += s[randomArray[i]];
            }

            return output;
        }
    }
}