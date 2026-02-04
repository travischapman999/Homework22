using System.ComponentModel;
using Workplace;

class Program
{
	public static void Main()
	{
		List<Employee> employees = new List<Employee> { new Manager(), new Developer()};
		foreach(Employee employee in employees) employee.CalculateBonus();
	}
}