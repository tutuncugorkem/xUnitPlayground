using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalculatorApp;
using Xunit;    

namespace xUnitTestProject
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_TwoNumbers_ReturnsCorrectSum()
        {
            // Arrange
            var calculator = new Calculator();
            int a = 5;
            int b = 3;
            // Act
            var result = calculator.Add(a, b);
            // Assert
            Assert.Equal(8, result);
        }

        [Fact]
        public void Divide_ByZero_ThrowsException()
        {
            var calculator = new Calculator();

            Assert.Throws<ArgumentException>(() => calculator.Divide(10, 0));
        }
    }
}
