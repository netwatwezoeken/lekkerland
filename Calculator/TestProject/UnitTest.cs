using ClassLibrary;

namespace TestProject;

public class UnitTest
{
    [Fact]
    public void Add_returns_the_sum_of_two_numbers()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(2, 3);

        // Assert
        Assert.Equal(5, result);
    }
}