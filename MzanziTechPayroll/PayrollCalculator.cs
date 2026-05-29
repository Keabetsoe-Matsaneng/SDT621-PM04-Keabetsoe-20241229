using System;
using System.Collections.Generic;
using System.Text;

namespace MzanziTechPayroll
{
    public class PayrollCalculator
    {
        private const decimal HOURLY_RATE = 950.00m;
        private const decimal UIF_RATE = 0.01m;
        private const decimal MEMBERSHIP_RATE = 0.13M;

        public decimal CalculateGrossPay(decimal hoursWorked)
        {
            return hoursWorked * HOURLY_RATE;
        }
        
        public decimal CalculateUIF(decimal grossPay)
        {
            return grossPay * UIF_RATE;
        }

        public decimal CalculatePAYE(decimal grossPay, int dependants)
        {
            return (grossPay - (grossPay * 0.0575m * dependants)) * 0.25m;
        }

        public decimal CalculateMembership(decimal grossPay)
        {
            return grossPay * MEMBERSHIP_RATE;
        }

        public decimal CalculateNetPay(decimal grossPay,
                                       decimal uif,
                                       decimal paye,
                                       decimal membership)
        {
            return grossPay - uif - paye - membership;
        }
    }
}
