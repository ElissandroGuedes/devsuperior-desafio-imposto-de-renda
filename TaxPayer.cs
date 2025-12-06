
namespace ContribuintesOOeLista
{
    public class TaxPayer
    {
        public double SalaryIncome;
        public double ServiceIncome;
        public double CapitalIncome;
        public double HealthSpending;
        public double EducationSpending;

        public TaxPayer()
        {
        }

        public double SalaryTax()
        {
            double monthlySalary = SalaryIncome / 12.0;

            if (monthlySalary < 3000.00)
            {
                return 0.0;
            }
            else if (monthlySalary < 5000.00)
            {
                return SalaryIncome * 0.10;
            }
            else
            {
                return SalaryIncome * 0.20;
            }
        }

        public double ServicesTax()
        {
            return ServiceIncome * 0.15;
        }

        public double CapitalTax()
        {
            return CapitalIncome * 0.20;
        }
        public double GrossTax()
        {
            return SalaryTax() + ServicesTax() + CapitalTax();
        }

        public double TaxRebate()
        {
            double rebate = HealthSpending + EducationSpending;
            double maxRebate = GrossTax();
            if (rebate > maxRebate)
            {
                return maxRebate * 0.30;
            }
            else
            {
                return rebate;
            }
        }

        public double NetTax()
        {
            return GrossTax() - TaxRebate();
        }
    }
}
