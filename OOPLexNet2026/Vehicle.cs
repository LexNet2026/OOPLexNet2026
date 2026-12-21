using System;
using System.Collections.Generic;
using System.Text;

namespace OOPLexNet2026
{
    internal class Vehicle : IDrivable
    {
        public string Brand { get; set; }

        public Vehicle(string brand)
        {
            Brand = brand;
        }

        public virtual string Drive(int distance)
        {
            return $"{GetType().Name} drove for {distance} km";
        }
    }

    internal class Car : Vehicle, IDrivable, IStoppable
    {
        public string CarModel { get; set; }
        public Car(string brand, string carmodel) : base(brand)
        {
            CarModel = carmodel;
        }

        public override string Drive(int distance)
        {
            return $"{base.Drive(distance)} in car";
        }

        public void Stop()
        {
            Console.WriteLine("Car stopped!");
        }
    }
    internal class Saab : Car
    {
        public Saab(string carmodel = "900") : base("SAAB", carmodel) 
        { 
        }

        public string SpecialMethod()
        {
            return "From Saab"; 
        }
    }
}
