using ContribuintesOOeLista;
using System.Globalization;

List<TaxPayer> lista = new List<TaxPayer>();

Console.Write("Quantos contribuintes você vai digitar: ");
int n = int.Parse(Console.ReadLine()!);
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Digite os dados do {i + 1}º contribuinte:");
    Console.Write("Renda anual com salário: ");
    double salaryIncome = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
    Console.Write("Renda anual com prestação de serviços: ");
    double serviceIncome = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
    Console.Write("Renda anual com ganho de capital: ");
    double capitalIncome = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
    Console.Write("Gastos médicos: ");
    double healthSpending = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
    Console.Write("Gastos educacionais: ");
    double educationSpending = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
    TaxPayer taxPayer = new TaxPayer
    {
        SalaryIncome = salaryIncome,
        ServiceIncome = serviceIncome,
        CapitalIncome = capitalIncome,
        HealthSpending = healthSpending,
        EducationSpending = educationSpending
    };
    lista.Add(taxPayer);
}

for(int i = 0; i < n; i++)
{
    TaxPayer taxPayer = lista[i];
    Console.WriteLine();
    Console.WriteLine($"Resumo do {i + 1}º contribuinte:");
    Console.WriteLine($"Imposto bruto total: {taxPayer.GrossTax():F2}");
    Console.WriteLine($"Abatimento: {taxPayer.TaxRebate():F2}");
    Console.WriteLine($"Imposto devido: {taxPayer.NetTax():F2}");
}

