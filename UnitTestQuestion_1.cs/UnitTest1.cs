using oop_assignment_2_2025_78853.Models;

namespace UnitTestQuestion_1.cs;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        // 1A
        [Theory]
        [InlineData("0831234567", true)]
        [InlineData("0859876543", true)]
        [InlineData("0899988776", true)]
        [InlineData("0891122334", true)]
        [InlineData("083 1234567", false)]
        [InlineData("08312345678", false)]
        [InlineData("0812345678", false)]
        void IrishNumberTest(string number, bool expected)
        {
            bool actual = ExamQuestion_1.ValidIrishNumberTest(number);
            var b = actual;
            Assert.Equal(expected, b);
        }
        
        
        // 1B
        [Theory]
        [InlineData("Bronze", 1)]
        [InlineData("Silver", 5)]
        [InlineData("Gold", 10)]
        [InlineData("Platinum", 15)]
        [InlineData("Diamond", 20)]
        [InlineData("Elite", 25)]
        [InlineData("", 0)]

        void IrishNumberDiscount(string members, int expectedDiscount)
        {
            int actual = ExamQuestion_1.GetDiscountPercentage(members);
            var b = actual;
            Assert.Equal(expectedDiscount, b);
        }
        
    }
    
    
}