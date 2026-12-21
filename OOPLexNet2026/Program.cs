namespace OOPLexNet2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part1();
            Vehicle v = new Vehicle("Volvo");
            Car c = new Car("BMW", "E39");

            Console.WriteLine(v.Drive(10));
            Console.WriteLine(c.Drive(15));
            //v.Stop();
            c.Stop(); 

        }

        private static void Part1()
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

            Employee admin = new Admin();
            Person admin2 = new Admin();
            Admin admin3 = new Admin();
            SuperAdmin superadmin = new SuperAdmin();

            DoSomething(p);
            DoSomething(e);
            DoSomething(a);
            DoSomething(admin);
            DoSomething(admin2);
            DoSomething(admin3);

            List<Person> people = new List<Person>
            {
                p,
                e,
                a,
                admin,
                admin2,
                admin3,
                superadmin
            };
        }

        private static void DoSomething(object p)
        {
            Console.WriteLine(p);
        }
    }
}
