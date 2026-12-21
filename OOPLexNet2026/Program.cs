namespace OOPLexNet2026
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //List<string> strings = new List<string>();

            //strings.

            string name = "Kalle";
            string res = name.AddString("Anka");
            Console.WriteLine(res);
            Console.WriteLine($"Long string: {res.IsLong}");
            Console.ReadKey();
            
            
            //Part1();
            Vehicle v = new Vehicle("Volvo");
            Car c = new Car("BMW", "E39");
            Saab s = new Saab();
            //Console.WriteLine(v.Drive(10));
            //Console.WriteLine(c.Drive(15));
            //Console.WriteLine(s.Drive(20));
            ////v.Stop();
            //c.Stop();
            //s.Stop();

            //Console.WriteLine(s.SpecialMethod());
            //Console.WriteLine(c.SpecialMethod());
            //Console.WriteLine(v.SpecialMethod());

            List<IDrivable> vehicles = new List<IDrivable>
            {
                v,
                c,
                s
            };

            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine(vehicle.Drive(50));
                Console.WriteLine(vehicle.Turn());
                Console.WriteLine(vehicle.Drive(50));
                Console.WriteLine(vehicle.Turn());
                Console.WriteLine(vehicle.Drive(50));
                Console.WriteLine(vehicle.Turn());

                //Unsafe cast
                //Saab saab = (Saab)vehicle;

                //Saab saab = vehicle as Saab;
                //if (saab != null)

                //if(vehicle is Saab)
                //{
                //    Saab saab = (Saab)vehicle;
                //    Console.WriteLine(saab.SpecialMethod());
                //}
                if (vehicle is Saab castedToSaab)
                    Console.WriteLine(castedToSaab.SpecialMethod());
            }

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
