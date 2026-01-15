using Xunit;
using Xunit.Abstractions;
using csharp;
using Xunit.Sdk;

namespace csharp.Tests
{
    
    public class InputTests
    {
        // Both standard output and standard error
        //[assembly: CaptureConsole]

        // Only standard output
        //[assembly: CaptureConsole(CaptureError = true)]

        // Only standard error
        //[assembly: CaptureConsole(CaptureOutput = true)]
        [Fact]
        public void IntEnteredIsInt()
        {
            // Arrange
            var pfdb = new PassForDB();
            bool result = pfdb.EnterIntTest("2");

            // Assert
            Assert.True(result);
        }
        [Fact]
        public void IntEnteredIsNotInt()
        {
            // Arrange
            var pfdb = new PassForDB();
            bool result = pfdb.EnterIntTest("A");

            // Assert
            Assert.False(result);
        }
        

        [Fact]
        public void ReadALogin ()
        {
            DBlogins dbl = new("pass");
            //dbl.CreateLoginsTableTest();
            //dbl.InsertIntoLoginsTableTest();
            var SingleLogin = dbl.ReadSingleLoginTest(1);
            //(1, 'gmail', 'dog@gmail.com', 'cat'),
            var ExpectedLogin = new Login("1", "gmail", "dog@gmail.com", "cat"," ");
            //Assert.NotEmpty(SingleLogin.account);
            //Assert.NotNull(SingleLogin.account);
            Console.WriteLine(SingleLogin);
            Console.WriteLine(ExpectedLogin);
            Assert.Equal(SingleLogin, ExpectedLogin);
            
        }
    }
}
