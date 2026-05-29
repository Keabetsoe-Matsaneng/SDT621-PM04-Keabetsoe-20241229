using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzanziTechPayroll;

namespace MzanziTechPayrollTests
{
    [TestClass]
    public sealed class PayrollCalculatorTests
    {
        [TestMethod]
        public void CalculateGrossPay_ShouldReturnCorrectValue()
        {
            // Arrange
            PayrollCalculator payroll = new PayrollCalculator();

            // Act
            decimal result = payroll.CalculateGrossPay(40);

            // Assert
            Assert.AreEqual(38000m, result);
        }

        [TestMethod]
        public void CalculateUIF_ShouldReturnCorrectValue()
        {
            PayrollCalculator payroll = new PayrollCalculator();

            decimal result = payroll.CalculateUIF(38000m);

            Assert.AreEqual(380m, result);
        }

        [TestMethod]
        public void CalculateMembership_ShouldReturnCorrectValue()
        {
            PayrollCalculator payroll = new PayrollCalculator();

            decimal result = payroll.CalculateMembership(38000m);

            Assert.AreEqual(4940m, result);
        }

        [TestMethod]
        public void CalculatePAYE_ShouldReturnCorrectValue()
        {
            PayrollCalculator payroll = new PayrollCalculator();

            decimal result =
                payroll.CalculatePAYE(38000m, 2);

            Assert.AreEqual(8407.50m, result);
        }

        [TestMethod]
        public void CalculateNetPay_ShouldReturnCorrectValue()
        {
            PayrollCalculator payroll = new PayrollCalculator();

            decimal result =
                payroll.CalculateNetPay(
                    38000m,
                    380m,
                    8407.50m,
                    4940m);

            Assert.AreEqual(24272.50m, result);
        }
    }
}
