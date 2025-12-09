using oop_assignment_2_2025_78853.Models;

namespace UnitTestQuestion_2.cs;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        // 2A
        [Theory]
        [InlineData(10, 2, "5")]
        [InlineData(10, 0, "Cannot divide by zero.")]
        [InlineData(0, 5, "0")]
        void Test2(int a, int b, string expected)
        {
            string result  = ExamQuestion2.Divide(a, b);
            Assert.Equal(expected, result);
        }
        
        
        // 2B
        [Theory]
        [InlineData("123", "123")]
        [InlineData("abc", "can not number entered")]
        void ParseNumberTest(string number, string expected)
        {
            string input = null;
            string result = ExamQuestion2.ParseNumber(input);
            Assert.Equal(expected, result);
        }
        
        // 2C
        [Theory]
        [InlineData(25, "Registration successful.")]
        [InlineData(18, "Registration successful.")]
        [InlineData(15, "User must be at least 18 to register.")]
        void RegisterUser(int age, string expected)
        {
            string result = ExamQuestion2.RegisterUser(age);
            Assert.Equal(expected, result);
        }
        
        
    }
}