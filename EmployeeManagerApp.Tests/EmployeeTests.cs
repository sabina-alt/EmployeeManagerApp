
using NUnit.Framework;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ReturnsTenPercent()
        {
            // Arrange
            var employee = new Employee
            {
                FullName = "Juan Dela Cruz",
                Department = "IT",
                Salary = 50000m
            };

            // Act
            decimal result = employee.CalculateAnnualBonus();

            // Assert
            Assert.That(result, Is.EqualTo(5000m));
        }

        [Test]
        public void CalculateAnnualBonus_ZeroSalary_ReturnsZero()
        {
            // Arrange
            var employee = new Employee
            {
                FullName = "Maria Santos",
                Department = "HR",
                Salary = 0m
            };

            // Act
            decimal result = employee.CalculateAnnualBonus();

            // Assert
            Assert.That(result, Is.EqualTo(0m));
        }
    }
}
