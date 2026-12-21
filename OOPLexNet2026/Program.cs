namespace OOPLexNet2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person(); 
            p.Name = "Kalle";
            //p.Salary = 20000; 
            //p.Department = "HR"; 
            Employee e = new Employee();
            e.Name = "Anna";
            e.Salary = 25000;
            //e.Department = "HR";
            Admin a = new Admin();
            a.Name = "Kim";
            a.Salary = 30000;
            a.Department = "IT"; 
        }
    }
}
