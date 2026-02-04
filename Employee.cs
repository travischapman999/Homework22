using System;
using System.Collections.Generic;
using System.Text;

namespace Workplace
{
    public class Employee
    {
        public virtual void CalculateBonus()
        {

        }
    }
    public class Manager:Employee
    {
        public override void CalculateBonus()
        {
            Console.WriteLine("Manager bonus: $1000");
        }
    }
    public class Developer:Employee
    {
        public override void CalculateBonus()
        {
            Console.WriteLine("Developer bonus: $500");
        }
    }
}
